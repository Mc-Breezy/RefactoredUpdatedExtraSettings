using Agents;
using AK;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using GTFO.API;
using Player;
using RefactoredUpdatedExtraSettings.Extensions;
using RefactoredUpdatedExtraSettings.Modules.Oxygen;
using System.Collections;
using UnityEngine;

namespace RefactoredUpdatedExtraSettings.Managers
{
    public class OxygenManager : ICheckpointEvent
    {
        /// <summary>
        /// REFERENCE: Consumption (t) = MaxOxygen/ConsumptionRate
        /// </summary>
        public OxygenManager() 
        {
            Instance = this;
            LevelAPI.OnEnterLevel += SetData;
            LevelAPI.OnBuildStart += OnBuildStart;
            ResetManager.SubscribeToCheckpointEvent(this, true);
            Logger.Debug("Setting up oxygen manager");
        }

        private void OnBuildStart()
        {
            if (!CustomUIManager.UI_Oxygen)
                return;

            CustomUIManager.UI_Oxygen.SetVisible(false);
        }

        public static OxygenManager? Instance { get; private set; }

        public bool IsActive { get; private set; }

        public float CurrentRelOxygen => _currentOxygen / MaxOxygen;
        public float OxygenNeededForRevive => _config.OxygenRelNeededForRevive;

        private bool UseBPM => _config.ScaleOffBPM;
        private float DefaultConsumption => _config.StandardConsumption;
        private float MaxOxygen => _config.OxygenCap;
        private bool InOxygenatedZone 
        {
            get 
            {
                if (_oxygenZones.Count == 0)
                    return false;

                return _oxygenZones.Contains(CurrentPlayerZoneIndex);
            }
        }
        private ZoneIndex CurrentPlayerZoneIndex => new (_localPlayer.DimensionIndex, _localPlayer.CourseNode.LayerType, _localPlayer.CourseNode.m_zone.LocalIndex);

        private bool _hasAddedAction;
        private Coroutine? _deathCoroutine;
        private List<ZoneIndex>? _oxygenZones;
        private PlayerAgent? _localPlayer;
        private OxygenConfig? _config;
        private float _currentOxygen, _dialogueTimer, _oxygenOnCheckpoint;

        public void SetData()
        {
            _localPlayer = PlayerManager.GetLocalPlayerAgent();
            _oxygenZones = new List<ZoneIndex>();
            CustomUIManager.UI_Oxygen.SetVisible(OxygenConfigSetup.HasEntry());
            CustomUIManager.UI_Oxygen.gameObject.SetActive(OxygenConfigSetup.HasEntry());
            IsActive = OxygenConfigSetup.HasEntry();
            if (!IsActive)
                return;

            if (!_hasAddedAction)
            {
                _localPlayer.ReviveInteraction.OnInteractionTriggered += (Action<PlayerAgent>)(source => OnRevive(source));
                _hasAddedAction = true;
            }
            _config = OxygenConfigSetup.GetCurrentValidEntry();

            _oxygenZones = _config.OxygenZones;

            _currentOxygen = MaxOxygen * _config.StartingRelOxygen;

            CustomUIManager.UI_Oxygen.FillOxygenMeter(CurrentRelOxygen);
            _localPlayer.Sound.Post(EVENTS.SYRINGE_USE);
        }

        public void UpdateUI()
            => CustomUIManager.UI_Oxygen.SetOxygen(CurrentRelOxygen);

        public void Update()
        {
            if (!IsActive)
                return;

            UpdateUI();

            if (_localPlayer.Locomotion.m_currentStateEnum == PlayerLocomotion.PLOC_State.Downed)
                UpdateDown();
            else
                UpdateLiving();

            _currentOxygen = Mathf.Clamp(_currentOxygen, 0f, MaxOxygen);

            if (_dialogueTimer > Time.time)
                return;
            TriggerVoiceWarning();
        }

        private void UpdateDown()
        {
            if (!_config.ConsumeOxygenWhileDown)
                return;

            if (CurrentRelOxygen > 1f)
                return;

            if (CurrentRelOxygen <= 0)
            {
                OxygenGone();
                return;
            }

            UpdateOxygen(InOxygenatedZone, _config.OxygenConsumptionWhileDown);
        }

        private void UpdateLiving()
        {
            if (CurrentRelOxygen > 1f)
                return;

            if (CurrentRelOxygen <= 0f)
            {
                OxygenGone();
                return;
            }

            float consumption = UseBPM ? DefaultConsumption : DefaultConsumption + (_localPlayer.Stamina.TirednessRelative / 10f);
            UpdateOxygen(InOxygenatedZone, consumption);
            //ConsumeOxygen(consumption);
        }

        private void UpdateOxygen(bool oxygenZone, float consumption)
        {
            consumption *= oxygenZone ? -1 : 1;
            ConsumeOxygen(consumption);
        }

        private void OxygenGone()
        {
            if (_localPlayer.Locomotion.m_currentStateEnum == PlayerLocomotion.PLOC_State.Downed)
                return;

            if (_deathCoroutine != null)
                return;

            PlayerDialogManager.WantToStartDialogForced(104, _localPlayer);
            _deathCoroutine = CoroutineManager.StartCoroutine(DeathSequence().WrapToIl2Cpp());
            Logger.Debug("Starting death sequence");
        }

        public void OnRevive(PlayerAgent source) 
        {
            if (!source.IsLocallyOwned)
                return;

            source.DecreaseOxygen(OxygenNeededForRevive);
            Logger.Debug("Subtracting oxygen for the revive");
        }

        public void OnLocalRevive()
        {
            GiveOxygen(OxygenNeededForRevive);
            CustomUIManager.UI_Oxygen.FillOxygenMeter(CurrentRelOxygen);
            _localPlayer.Sound.Post(EVENTS.SYRINGE_USE);
            _localPlayer.FPSCamera.HUDGlassShatter.SetGlassShatterProgression(0f);
            CellSound.SetGlobalRTPCValue(GAME_PARAMETERS.VISOR_STRANGLE_SEQUENCE, 0f);
            CellSound.SetGlobalRTPCValue(GAME_PARAMETERS.SOUND_EFFECT_MUFFLE, 0f);
            Logger.Debug("You have been revived");
        }

        private void GiveOxygen(float amount) 
        {
            amount *= MaxOxygen;
            _currentOxygen += amount;
            Logger.Debug($"Giving {amount} amount of oxygen");
        }

        public void ConsumeOxygen(float amount)
        {
            _currentOxygen -= amount * Time.deltaTime;
        }

        public void DrainOxygen(float relAmount)
        {
            _currentOxygen -= relAmount * MaxOxygen;
            Logger.Debug($"Consuming {relAmount} amount of oxygen");
        }

        public void OnCheckpointReload()
        {
            _localPlayer = PlayerManager.GetLocalPlayerAgent();
            _localPlayer.FPSCamera.HUDGlassShatter.SetGlassShatterProgression(0f);
            CellSound.SetGlobalRTPCValue(GAME_PARAMETERS.VISOR_STRANGLE_SEQUENCE, 0f);
            CellSound.SetGlobalRTPCValue(GAME_PARAMETERS.SOUND_EFFECT_MUFFLE, 0f);
            _currentOxygen = _oxygenOnCheckpoint;
            CustomUIManager.UI_Oxygen.FillOxygenMeter(CurrentRelOxygen);
            _localPlayer.Sound.Post(EVENTS.SYRINGE_USE);
        }

        public void OnCheckpointStored()
        {
            _oxygenOnCheckpoint = _currentOxygen;
        }

        private void TriggerVoiceWarning()
        {
            _dialogueTimer = Time.time + 90f;
            if (CurrentRelOxygen > 0.5f)
                return;

            if (CurrentRelOxygen <= 0.5f && CurrentRelOxygen > 0.25f)
                PlayerDialogManager.WantToStartDialog(101, _localPlayer);
            else if (CurrentRelOxygen <= 0.25f && CurrentRelOxygen > 0.1f)
                PlayerDialogManager.WantToStartDialog(102, _localPlayer);
            else if (CurrentRelOxygen <= 0.1)
                PlayerDialogManager.WantToStartDialog(103, _localPlayer);
        }

        private IEnumerator DeathSequence()
        {
            float deathTimer = Time.time + 10;
            float shatterProgress = 0f;

            CellSound.SetGlobalRTPCValue(GAME_PARAMETERS.VISOR_STRANGLE_SEQUENCE, 100);
            CellSound.SetGlobalRTPCValue(GAME_PARAMETERS.SOUND_EFFECT_MUFFLE, 100);
            _localPlayer.Sound.Post(EVENTS.VISOR_CRACK_LOOP);
            while (Time.time < deathTimer)
            {
                if (CurrentRelOxygen <= 0f)
                {
                    shatterProgress += 0.1f * Time.deltaTime;
                    _localPlayer.FPSCamera.HUDGlassShatter.SetGlassShatterProgression(shatterProgress);
                }
                else
                {
                    _localPlayer.FPSCamera.HUDGlassShatter.SetGlassShatterProgression(0f);
                    CellSound.SetGlobalRTPCValue(GAME_PARAMETERS.VISOR_STRANGLE_SEQUENCE, 0f);
                    CellSound.SetGlobalRTPCValue(GAME_PARAMETERS.SOUND_EFFECT_MUFFLE, 0f);
                    _localPlayer.Sound.Post(EVENTS.VISOR_CRACK_LOOP_STOP);
                    _deathCoroutine = null;
                    yield break;
                }
                yield return null;
            }

            yield return null;

            _localPlayer.Sound.Post(EVENTS.VISOR_CRACK_LOOP_STOP);
            _localPlayer.Damage.FallDamage(_localPlayer.Damage.HealthMax);

            yield return null;

            //_localPlayer.Sound.Post(EVENTS.VISOR_COLLAPSE);
            _deathCoroutine = null;
        }
    }
}
