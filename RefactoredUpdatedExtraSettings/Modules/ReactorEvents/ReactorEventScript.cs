using AK;
using GameData;
using InjectLib.FieldInjection;
using LevelGeneration;
using Player;
using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;
using RefactoredUpdatedExtraSettings.Extensions;
using RefactoredUpdatedExtraSettings.Managers;
using SNetwork;
using UnityEngine;

namespace RefactoredUpdatedExtraSettings.Modules.ReactorEvents
{
#nullable disable
    public class ReactorEventScript : MonoBehaviour, ICheckpointEvent
    {
        private LG_WardenObjective_Reactor _reactor;
        private ReactorLocation _reactorLocationData;
        private List<LG_ComputerTerminal> _selectedTerminals;
        private List<LG_PowerGenerator_Core> _selectedGenerators;
        private Queue<Action> _onVerifyDone;
        private bool IsReactorInactive => _reactor.m_currentState.status == eReactorStatus.Inactive_Idle || GameStateManager.CurrentStateName != eGameStateName.InLevel;
        private int CurrentWave 
        {
            get => _reactor ? _reactor.m_currentWaveCount : 0;
        }
        private int ObjectivesNeeded 
        {
            get 
            {
                if (!TryGetCurrentReactorEvent(out ReactorEvent rEvent))
                    return 0;

                return rEvent.AmountNeeded > 0 ? rEvent.AmountNeeded : rEvent.VerifyConditions.Count;
            }
        }
        private int _objectiveCompleted;
        private float _malfunctionTimer;
        private bool _showTimer, _startMalfunction, _canChangeLights, _canTriggerVerifyAction;

        private bool TryGetCurrentReactorEvent(out ReactorEvent reactorEvent) 
        {
            if (!_reactorLocationData.ReactorEvents.ContainsKey(CurrentWave))
            {
                reactorEvent = null;
                return false;
            }

            reactorEvent = _reactorLocationData.GetReactorEvent(CurrentWave);
            return true;
        }

        public void Setup(LG_WardenObjective_Reactor reactor, ReactorLocation location)
        {
            _reactor = reactor;
            _reactorLocationData = location;
            _onVerifyDone = new Queue<Action>();
            _selectedTerminals = new List<LG_ComputerTerminal>();
            _selectedGenerators = new List<LG_PowerGenerator_Core>();

            ResetManager.SubscribeToCheckpointEvent(this);

            foreach (KeyValuePair<int, ReactorEvent> kvp in location.ReactorEvents)
                EvaluateReactorEvents(kvp.Key, kvp.Value);

            Logger.Debug($"Successfully set up {reactor.PublicName}");
        }

        private void EvaluateReactorEvents(int wave, ReactorEvent rEvent)
        {
            if (rEvent.VerifyConditions.Count == 0)
            {
                Logger.Debug($"Detected no verify conditions for wave: {wave}");
                return;
            }

            List<SubReactorEventInfo> verifyConditions = rEvent.VerifyConditions;
            for (int i = 0; i < verifyConditions.Count; i++)
                EvaluateVerifyConditions(wave, verifyConditions[i]);
        }

        private void EvaluateVerifyConditions(int waveNumber, SubReactorEventInfo conditionInfo)
        {
            switch (conditionInfo.Type)
            {
                case ReactorEventConverter.TypeDiscriminator.ReactorTerminalEvent:
                    ReactorTerminalEvent terminalEvent = (ReactorTerminalEvent)conditionInfo;
                    LG_ComputerTerminal terminal = SelectValidTerminal(terminalEvent.ZoneInfo);
                    if (!terminal)
                    {
                        Logger.Error("Could not find terminal!");
                        return;
                    }

                    bool isUplink = terminalEvent.UplinkInfo != null && terminalEvent.UplinkInfo.NumberOfRounds > 0;
                    terminal.SetupAsReactorTerminalEvent(_reactor, terminalEvent, isUplink);
                    FieldInjector<LG_ComputerTerminal>.TrySetManagedField(terminal, CustomFieldInjector.ReactorWaveNumber, waveNumber.ToString());
                    _selectedTerminals.Add(terminal);
                    break;
                case ReactorEventConverter.TypeDiscriminator.GeneralReactorEvent:
                    GeneralReactorEvent generalEvent = (GeneralReactorEvent)conditionInfo;
                    if (generalEvent.IsHSUExtraction) 
                    {
                        SetupHSUCore(generalEvent);
                    }
                    else
                    {
                        LG_PowerGenerator_Core validCore = SelectValidPowerGenerator(generalEvent.ZoneInfo);
                        if (!validCore) 
                        {
                            Logger.Error("Could not find valid power generator core");
                            return;
                        }

                        validCore.SetupAsReactorGenerator(_reactor, generalEvent);
                        FieldInjector<LG_PowerGenerator_Core>.TrySetManagedField(validCore, CustomFieldInjector.CustomGeneratorType, ECustomGeneratorType.ReactorGenerator.ToString());
                    }
                    break;
                default:
                    Logger.Error($"There is no condition type for {conditionInfo.Type}");
                    return;
            }
        }

        private LG_ComputerTerminal SelectValidTerminal(ZoneIndex zoneIndex) 
        {
            LG_ComputerTerminal terminal = GlobalLevelManager.GetTerminalFromCommandFilter(zoneIndex, (TERM_Command)ECustomCommandType.ReactorTerminalBackdoor);

            if (_selectedTerminals.Contains(terminal))
            {
                Logger.Warning($"{terminal.PublicName} is already chosen for the reactor!");
                return SelectValidTerminal(zoneIndex);
            }

            return terminal;
        }

        private LG_PowerGenerator_Core SelectValidPowerGenerator(ZoneIndex zoneIndex)
        {
            LG_PowerGenerator_Core core = GlobalLevelManager.GetPowerGenerator(zoneIndex);

            if (_selectedGenerators.Contains(core))
            {
                Logger.Warning($"{core.PublicName} is already chosen for the reactor!");
                return SelectValidPowerGenerator(zoneIndex);
            }

            return core;
        }

        public void OnReactorEventCompleted(List<WardenObjectiveEventData> wardenEvents) 
        {
            if (!_reactor.ReadyForVerification) 
            {
                _onVerifyDone.Enqueue(() => 
                {
                    OnReactorEventCompleted(wardenEvents);
                });

                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", "WARNING: EVENT WAS COMPLETED OUT OF SEQUENCE!", false, 200, 3f);
                Logger.Warning("Event was completed out of verification phase! Queueing event for next phase");
                return;
            }

            _objectiveCompleted++;

            GlobalLevelManager.ExecuteWardenEventsInList(wardenEvents);

            if (_objectiveCompleted == ObjectivesNeeded) 
            {
                VerifyCurrentSequence();
                _objectiveCompleted = 0;
            }
            else
            {
                if (!TryGetCurrentReactorEvent(out ReactorEvent rEvent))
                    return;

                string formattedString = string.Format(rEvent.CompletedObjectiveMessage, _objectiveCompleted, ObjectivesNeeded);
                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", formattedString, false, 200, 3f);
            }
        }

        private void Update() 
        {
            if (IsReactorInactive)
                return;

            UpdateEvents();

            HandleMalfunction();
        }

        private void UpdateEvents() 
        {
            if (!TryGetCurrentReactorEvent(out ReactorEvent rEvent))
                return;

            if (rEvent.GoToCustomState)
                _reactor.AttemptInteract(rEvent.TargetState);

            if (_reactor.m_currentState.verifyFailed && rEvent.ExplodeOnVerifyFail)
                VerifyFailed();

            if (!_reactor.ReadyForVerification)
                return;

            if (_onVerifyDone.Count > 0)
            {
                for (int i = 0; i < _onVerifyDone.Count; i++)
                    _onVerifyDone.Dequeue()?.Invoke();
                return;
            }

            if (rEvent.AutoVerify)
            {
                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", rEvent.CompletedObjectiveMessage, false, 200, 3f);
                VerifyCurrentSequence();
            }


            string formattedGUIMessage = string.Format(rEvent.GUIMessage, _objectiveCompleted, ObjectivesNeeded);
            string zoneFragmentString = WardenObjectiveManager.ReplaceFragmentsInString(_reactor.OriginLayer, _reactor.WardenObjectiveChainIndex, formattedGUIMessage, true);
            _reactor.SetGUIMessage(true, zoneFragmentString, ePUIMessageStyle.Bioscan);
        }
        private void HandleMalfunction() 
        {
            if (!_startMalfunction || _reactor.m_currentState.status != eReactorStatus.Active_Idle)
                return;

            string GUIMessage = string.Empty;

            if (TryGetCurrentReactorEvent(out ReactorEvent rEvent))
                GUIMessage = rEvent.MalfunctionGUI;
            else
                GUIMessage = "<color=red>reactor malfunction in:</color>".ToUpper();

            float time = _malfunctionTimer -= Time.deltaTime;
            GuiManager.PlayerLayer.m_objectiveTimer.UpdateTimerTitle(GUIMessage);
            GuiManager.PlayerLayer.m_objectiveTimer.UpdateTimerText(time, time, Color.yellow);

            if (_showTimer)
            {
                GuiManager.PlayerLayer.m_objectiveTimer.SetTimerActive(true);
                _showTimer = false;
            }

            if (_malfunctionTimer <= 0) 
            {
                VerifyFailed();
                _startMalfunction = false;
            }
        }

        private void VerifyFailed() 
        {
            _reactor.m_sound.Post(EVENTS.R8_EXPLOSION);
            PlayerAgent agent = PlayerManager.GetLocalPlayerAgent();
            agent.Damage.ExplosionDamage(agent.Damage.HealthMax, Vector3.zero, Vector3.zero);
        }

        private void SetupHSUCore(GeneralReactorEvent generalInfo) 
        {
            Logger.Error("TO-DO: IMPLEMENT XD");
        }

        private void VerifyCurrentSequence() 
        {
            if (!SNet.IsMaster)
                return;

            _reactor.OnTerminalStartupSequenceVerify();
        }

        public void OnCheckpointReload()
        {

        }

        public void OnCheckpointStored()
        {

        }

        private void OnDestroy()
        {
            _selectedTerminals = null;
            _selectedGenerators = null;
            _onVerifyDone = null;
            Logger.Debug("Reactor destroyed!");
        }
    }
}
