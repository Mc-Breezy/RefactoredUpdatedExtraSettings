using AIGraph;
using AK;
using ChainedPuzzles;
using GTFO.API;
using LevelGeneration;
using RefactoredUpdatedExtraSettings.Modules.HackDoor;
using RefactoredUpdatedExtraSettings.Patches;
using SNetwork;

namespace RefactoredUpdatedExtraSettings.Managers
{
#nullable disable
    public class HackDoorSetupManager : ICheckpointEvent
    {
        public static HackDoorSetupManager Instance { get; private set; }

        private Dictionary<ZoneIndex, HackDoorInformation> hackDoors;
        public HackDoorSetupManager() 
        {
            LevelAPI.OnLevelCleanup += OnCleanUp;
            HackSecurityDoorPatch.OnChainedPuzzleSetup += EvaluateChainedPuzzle;
            Instance = this;
            hackDoors = new Dictionary<ZoneIndex, HackDoorInformation>();
            ResetManager.SubscribeToCheckpointEvent(Instance, true);
            Logger.Debug("Creating HackDoor Manager");
        }

        private void OnCleanUp()
        {
            hackDoors.Clear();
            Logger.Debug("Clearing HackDoor entries");
        }


        public void OnCheckpointReload()
        {
            if (hackDoors.Count == 0)
                return;

            foreach (KeyValuePair<ZoneIndex, HackDoorInformation> doors in hackDoors)
            {
                LG_SecurityDoor_Locks securityLock = doors.Value.Locks;
                securityLock.m_intHack.Hackable = securityLock.GetComponent<LG_GenericHackable>().Cast<iHackable>();
                if (securityLock.m_intHack.Hackable != null)
                    return;

                SetupHack(doors.Value.Instance, securityLock, doors.Value.EntryInformation);
                Logger.Debug("Could find hackable on door, setting up another one");
            }
        }

        public void OnCheckpointStored()
        {
            if (hackDoors.Count == 0)
                return;

            foreach (KeyValuePair<ZoneIndex, HackDoorInformation> doors in hackDoors)
            {
                pDoorState currentState = doors.Value.Locks.m_door.m_sync.GetCurrentSyncState();

                if (currentState.status != eDoorStatus.Open)
                    return;

                Logger.Debug($"Removing {doors.Value.Locks.m_door.m_serialNumber} from hackdoors because it is already open");
                hackDoors.Remove(doors.Key);
            }
        }

        private void EvaluateChainedPuzzle(ChainedPuzzleInstance instance, LG_SecurityDoor_Locks doorLock) 
        {
            if (!HackdoorConfigSetup.HasEntry())
                return;

            List<HackdoorEntry> entries = HackdoorConfigSetup.GetCurrentValidEntry();
            for (int i = 0; i < entries.Count; i++)
            {
                HackdoorEntry entry = entries[i];
                if (!instance.Data.persistentID.Equals(entry.ChainedPuzzleID))
                    continue;

                HackDoorInformation info = new HackDoorInformation(doorLock, instance, entry);
                LG_Zone puzzleZone = doorLock.ChainedPuzzleToSolve.m_sourceArea.m_zone;
                ZoneIndex index = new ZoneIndex(puzzleZone.DimensionIndex, puzzleZone.Layer.m_type, puzzleZone.LocalIndex);

                SetupHack(instance, doorLock, entry);
                hackDoors.Add(index, info);
                Logger.Debug($"Setting up hack lock on ChainedPuzzleID: {entry.ChainedPuzzleID}");
            }
        }

        private void SetupHack(ChainedPuzzleInstance instance, LG_SecurityDoor_Locks doorLock, HackdoorEntry entry) 
        {
            doorLock.m_intOpenDoor.SetActive(false);
            doorLock.m_intHack.SetActive(true);

            LG_GenericHackable hackLock = doorLock.gameObject.AddComponent<LG_GenericHackable>();
            CellSoundPlayer player = new CellSoundPlayer(doorLock.transform.position);

            if (entry.BypassSecurityScan)
                hackLock.OnHackSuccess += (Action)(() =>
                {
                    doorLock.m_door.m_sync.AttemptDoorInteraction(eDoorInteractionType.Unlock);
                    pChainedPuzzleInteraction interaction = new pChainedPuzzleInteraction()
                    {
                        type = eChainedPuzzleInteraction.Solve
                    };
                    doorLock.ChainedPuzzleToSolve.AttemptInteract(interaction);
                });
            else
                hackLock.OnHackSuccess += doorLock.OnPuzzleHackIntroSolved;

            hackLock.OnHackSuccess += (Action)(() => player.Stop());
            hackLock.Setup();
            hackLock.OnHackingMiss += (Action<AIG_CourseNode>)(node => 
            {
                player.Post(EVENTS.HACKING_PUZZLE_LOCK_ALARM);
                if (entry.SpawnEnemyWaveOnHackMiss)
                {
                    player.Post(EVENTS.APEX_PUZZLE_START_ALARM);
                    Mastermind.Current.TriggerSurvivalWave(node, entry.SurvivalWaveSetting, entry.SurvivalWavePopulation, out _);
                }
                NoiseManager.MakeNoise(new NM_NoiseData() 
                {
                    noiseMaker = null, 
                    node = node,
                    position = node.Position,
                    radiusMin = 9,
                    radiusMax = 12,
                    yScale = 1,
                    type = NM_NoiseType.Detectable,
                    includeToNeightbourAreas = true,
                    raycastFirstNode = false
                });
            });

            doorLock.m_intHack.Hackable = hackLock.Cast<iHackable>();

            if (doorLock.m_hasAlarm)
                doorLock.m_intHack.InteractionMessage = $"Security Bypass Needed <color=red>[Warning: {instance.Data.PublicAlarmName} detected]</color>";
            else
                doorLock.m_intHack.InteractionMessage = "Security Bypass Needed";
        }

        public class HackDoorInformation
        {
            public LG_SecurityDoor_Locks Locks;
            public ChainedPuzzleInstance Instance;
            public HackdoorEntry EntryInformation;

            public HackDoorInformation(LG_SecurityDoor_Locks locks,
                ChainedPuzzleInstance puzzle,
                HackdoorEntry entry)
            {
                Locks = locks;
                Instance = puzzle;
                EntryInformation = entry;
            }
        }
    }
}
