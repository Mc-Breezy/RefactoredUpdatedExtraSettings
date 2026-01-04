using AK;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using LevelGeneration;
using Player;
using RefactoredUpdatedExtraSettings.Managers;
using SNetwork;
using System.Collections;
using UnityEngine;

namespace RefactoredUpdatedExtraSettings.Modules.EnvironmentHazards.TentacleTrap
{
    public class TentacleTrapEnemy : MonoBehaviour
    {
        public TentacleTrapEnemy(IntPtr ptr) : base(ptr) { }

        private ParticleSystem? _tentacleOutParticleSystem;
        private ParticleSystem? _idleParticleSystem;
        private TentacleTrapDamage? _tentacleDamage;
        private CustomGPUCurvy _curvy;
        private PlayerAgent _target;
        private float _cooldownTimer;
        private float _damageTimer;
        private float _soloPlayerDamageTimer;
        private bool _attachedToTarget;
        private bool _isBeingDestroyed;

        private void Start() => Setup();

        public void Setup()
        {
            _tentacleDamage = gameObject.transform.FindChild("Damage").gameObject.AddComponent<TentacleTrapDamage>();
            _tentacleDamage.SetupFromTrap(this);
            _tentacleOutParticleSystem = gameObject.transform.GetChild(0).GetComponent<ParticleSystem>();
            _idleParticleSystem = gameObject.transform.GetChild(1).GetComponent<ParticleSystem>();
            _curvy = gameObject.AddComponent<CustomGPUCurvy>();
            _curvy.Setup(7, 3f, GPUCurvyType.StrikerBig, true);
            _curvy.SetTiming(0.95f, 0.05f, 1f);
            _idleParticleSystem.Play(true);
            _cooldownTimer = Builder.SessionSeedRandom.Range(0.0f, 10f);
            Logger.Debug("Setting up tentacle trap");
        }

        private void OnTentacleOut(PlayerAgent target) 
        {
            //_curvy.Attack(target.EyePosition);
            _curvy.Attack(target);
            _curvy.Sound.Post(EVENTS.DESERT_BOSS_TENTACLE_ATTACK);
            _tentacleOutParticleSystem.Play(true);
            _cooldownTimer = Time.time + 30f;
            Logger.Debug("Tentacle is going out!");
        }

        public void AttachToTarget(PlayerAgent target)
        {
            _target = target;
            _soloPlayerDamageTimer = Time.time + 6f;
            _attachedToTarget = true;
            if (PlayerManager.GetLocalPlayerAgent().PlayerSlotIndex == target.PlayerSlotIndex)
                GrabTarget(target);
            else
                SyncGrabTarget(target.PlayerSlotIndex);

            if (GlobalLevelManager.IsSinglePlayer())
                _curvy.Release();
        }

        private void GrabTarget(PlayerAgent target)
        {
            CommonGrabTarget(target);
            target.PlayerCharacterController.SetEnabled(false);
            target.FPSCamera.PouncerScreenFX.SetCovered(true);
            _target.FPItemHolder.FPSArms.SetVisible(false);
            _curvy.GPUCurvy.IsVisible = false;
            PlayerDialogManager.WantToStartDialogForced(94, target);
        }

        private void CommonGrabTarget(PlayerAgent target)
        {
            _target.Inventory.AllowedToWieldItem = false;
            if (target.Inventory.WieldedSlot == InventorySlot.InLevelCarry && SNet.IsMaster)
                PlayerBackpackManager.WantToDropItem_Local(target.Inventory.WieldedItem.Get_pItemData(), target.Position, target.Rotation);
            else
                target.Inventory.UnWield();
        }

        private void SyncGrabTarget(int playerSlotIndex) 
        {
            if (!PlayerManager.TryGetPlayerAgent(ref playerSlotIndex, out PlayerAgent result))
            {
                Logger.Warning("Could not get player agent for slot index: " + playerSlotIndex);
                return;
            }
            CommonGrabTarget(result);
        }

        private void TargetOut(PlayerAgent target) 
        {
            CommonTargetOut(target);
            target.PlayerCharacterController.SetEnabled(true);
            target.FPSCamera.PouncerScreenFX.SetCovered(false);
            _target.FPItemHolder.FPSArms.SetVisible(true);
            PlayerBackpackManager.WieldLastEquippedGear();
        }

        private void CommonTargetOut(PlayerAgent target)
        {
            target.Inventory.AllowedToWieldItem = true;
        }

        private void SyncTargetOut(int playerSlotIndex)
        {
            if (!PlayerManager.TryGetPlayerAgent(ref playerSlotIndex, out PlayerAgent result))
            {
                Logger.Warning("Could not get player agent for slot index: " + playerSlotIndex);
                return;
            }
            CommonTargetOut(result);
        }

        private void OnTentacleIn()
        {
            _curvy.Release();
            ReleaseTarget();
        }

        private void ReleaseTarget()
        {
            _attachedToTarget = false;
            _curvy.Release();
            if (!_target)
                return;

            if (PlayerManager.GetLocalPlayerAgent().PlayerSlotIndex == _target.PlayerSlotIndex)
                TargetOut(_target);
            else
                SyncTargetOut(_target.PlayerSlotIndex);

            _target = null;
        }

        private void Update() 
        {
            if (GameStateManager.CurrentStateName != eGameStateName.InLevel)
                return;

            if (_attachedToTarget)
            {
                UpdateHeldTarget();
                return;
            }

            if (_cooldownTimer > Time.time)
                return;

            if (!PlayerManager.TryGetCloseEnoughPlayerAgent(gameObject.transform.position, 10f, out PlayerAgent closestAgent))
                return;

            if (!closestAgent || closestAgent.Owner.IsBot)
                return;

            if (Physics.Linecast(gameObject.transform.position, closestAgent.EyePosition, LayerManager.MASK_DEFAULT) || !closestAgent.PlayerCharacterController.enabled)
                return;

            OnTentacleOut(closestAgent);
        }

        private void UpdateHeldTarget()
        {
            if (!_target.Alive)
            {
                //_target.Locomotion.ChangeState(PlayerLocomotion.PLOC_State.Downed);
                OnTargetDead();
                return;
            }

            if (_damageTimer > Time.time)
                return;

            DamageTarget();
        }

        private void DamageTarget()
        {
            if (!_target)
                return;

            if (_soloPlayerDamageTimer < Time.time && GlobalLevelManager.IsSinglePlayer())
            {
                ReleaseTarget();
                return;
            }

            _damageTimer = Time.time + 3f;
            _target.Damage.FallDamage(1.5f);
            PlayerDialogManager.WantToStartDialogForced(49, _target);
            if (_target.IsLocallyOwned && _curvy.GPUCurvy != null)
                _curvy.GPUCurvy.IsVisible = false;
        }

        private void OnTargetDead()
        {
            _curvy.Release();
            _target.FPSCamera.PouncerScreenFX.SetCovered(false);
        }

        public void OnDead()
        {
            _idleParticleSystem.Stop();
            OnTentacleIn();
            if (_curvy)
                _curvy.OnDead();
            if (!_isBeingDestroyed)
                StartCoroutine(DeathSequence().WrapToIl2Cpp());
            Logger.Debug("Tentacle trap dead :d");
            enabled = false;
        }

        private IEnumerator DeathSequence()
        {
            while(gameObject.transform.localScale != Vector3.zero)
            {
                gameObject.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, Vector3.zero, Time.deltaTime);
                yield return null;
            }

            Logger.Debug("Tentacle Trap Destroyed");
            //GameObject.Destroy(gameObject);
        }

        private void OnDestroy()
        {
            _isBeingDestroyed = true;
            OnDead();
        }
    }
}
