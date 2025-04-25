using ChainedPuzzles;
using GameData;
using GTFO.API;
using Il2CppSystem.Reflection;
using LevelGeneration;
using Player;
using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;
using SNetwork;
using UnityEngine;

namespace RefactoredUpdatedExtraSettings.Managers
{
#nullable disable
    public class GlobalLevelManager
    {
        public GlobalLevelManager()
        {
            Instance = this;
            s_reactorsInLevel = new();
            s_generatersPerZone = new();
            s_serialNumberToObject = new();
            LevelAPI.OnLevelCleanup += OnLevelCleanup;
        }

        public GlobalLevelManager Instance { get; private set; }

        private static Dictionary<ZoneIndex, LG_WardenObjective_Reactor> s_reactorsInLevel;
        private static Dictionary<ZoneIndex, List<LG_PowerGenerator_Core>> s_generatersPerZone;
        private static Dictionary<int, object> s_serialNumberToObject;

        public static bool IsSinglePlayer()
        {
            List<PlayerAgent> agents = PlayerManager.PlayerAgentsInLevel.ToArray().ToList();
            if (agents.Count == 1)
                return true;

            return agents.TrueForAll(p => p.Owner.IsMaster ||  p.Owner.IsBot);
        }

        public static EV_Sphere CreateEVSphere(Vector3 position, bool invert, int effectOrder, eEffectVolumeContents content, Vector2 minMaxRange, eEffectVolumeModification modification, float modificationScale)
        {
            EV_Sphere sphere = new EV_Sphere();
            sphere.position = position;
            sphere.invert = invert;
            sphere.effectOrder = effectOrder;
            sphere.contents = content;
            sphere.minRadius = minMaxRange.x;
            sphere.maxRadius = minMaxRange.y;
            sphere.modification = modification;
            sphere.modificationScale = modificationScale;
            EffectVolumeManager.RegisterVolume(sphere);
            return sphere;
        }

        public static FogSphereAllocator CreateFogSphere(Vector3 position, float range, Color radiance, float intensity, float density) 
        {
            FogSphereAllocator fogSphere = new FogSphereAllocator();
            if (!fogSphere.TryAllocate())
            {
                Logger.Warning("Could not allocate fog sphere");
                return null;
            }

            fogSphere.SetPositionRange(position, range);
            fogSphere.SetRadiance(radiance, intensity);
            fogSphere.SetDensity(density);
            return fogSphere;
        }

        public static LG_WardenObjective_Reactor GetReactor(ZoneIndex reactorLocation)
        {
            if (!s_reactorsInLevel.ContainsKey(reactorLocation))
            {
                Logger.Warning("Could not get reactor in location");
                return null;
            }

            return s_reactorsInLevel[reactorLocation];
        }

        public static void AddReactor(ZoneIndex zoneInfo, LG_WardenObjective_Reactor reactor) 
        {
            if (s_reactorsInLevel.ContainsKey(zoneInfo))
            {
                Logger.Warning($"{reactor.PublicName} has already been added to list");
                return;
            }

            s_reactorsInLevel.Add(zoneInfo, reactor);
            Logger.Debug($"Adding Reactor_{reactor.m_serialNumber} to reactor list");
        }

        public static void SortGenerator(LG_PowerGenerator_Core core) 
        {
            ZoneIndex index = new ZoneIndex(core.SpawnNode.m_dimension.DimensionIndex, core.OriginLayer, core.SpawnNode.m_zone.LocalIndex);
            if (s_generatersPerZone.ContainsKey(index))
                s_generatersPerZone[index].Add(core);
            else
                s_generatersPerZone.Add(index, new List<LG_PowerGenerator_Core>() { core });
        }

        public static void AddRelatedObjects(int serialNumber, object obj) 
        {
            if (s_serialNumberToObject.ContainsKey(serialNumber))
            {
                Logger.Warning($"This serial number: {serialNumber} already exists in the dictionary");
                return;
            }

            s_serialNumberToObject.Add(serialNumber, obj);
        }

        public static object GetRelatedObjects(int serialNumber) 
        {
            if (!s_serialNumberToObject.ContainsKey(serialNumber))
            {
                Logger.Warning($"Dictionary does not contain this serial number: {serialNumber}");
                return null;
            }

            return s_serialNumberToObject[serialNumber];
        }

        public static LG_ComputerTerminal GetComputerTerminal(ZoneIndex zoneInfo, bool useSessionSeed = true) 
        {
            if (!Builder.CurrentFloor.TryGetZoneByLocalIndex(zoneInfo.Dimension, zoneInfo.Layer, zoneInfo.Zone, out LG_Zone targetZone))
            {
                Logger.Error("Could not find zone!");
                return null;
            }

            int terminalCount = targetZone.TerminalsSpawnedInZone.Count;
            if (!useSessionSeed)
                NetworkManager.GenerateRandomNumber(0, terminalCount);
            int randomInt = useSessionSeed ? Builder.SessionSeedRandom.Range(0, terminalCount) : NetworkManager.RandomInt;

            return targetZone.TerminalsSpawnedInZone[randomInt];
        }

        public static LG_ComputerTerminal GetTerminalFromCommandFilter(ZoneIndex zoneInfo, TERM_Command filter) 
        {
            LG_ComputerTerminal terminal = GetComputerTerminal(zoneInfo);

            if (terminal.m_command.HasRegisteredCommand(filter))
                return GetTerminalFromCommandFilter(zoneInfo, filter);
            else
                return terminal;
        }

        public static LG_PowerGenerator_Core GetPowerGenerator(ZoneIndex zoneInfo, bool useSessionSeed = true) 
        {
            if (!s_generatersPerZone.ContainsKey(zoneInfo))
            {
                Logger.Error($"There are no generators in {zoneInfo.ToString()}!");
                return null;
            }

            if (!useSessionSeed)
                NetworkManager.GenerateRandomNumber(0, s_generatersPerZone[zoneInfo].Count);
            int randomInt = useSessionSeed ? Builder.SessionSeedRandom.Range(0, s_generatersPerZone[zoneInfo].Count) : NetworkManager.RandomInt;
            return s_generatersPerZone[zoneInfo][randomInt];
        }

        public static ChainedPuzzleInstance CreateChainedPuzzle(LG_Area area, Vector3 position, Transform parent, TerminalCommandInfo info, bool safeGuard = false) 
            => CreateChainedPuzzle(area, position, parent, info.ChainedPuzzleID, safeGuard);

        public static ChainedPuzzleInstance CreateChainedPuzzle(LG_Area area, Vector3 position, Transform parent, uint id, bool safeGuard = false)
        {
            uint creationID = id > 0 ? id : 0;
            if (creationID == 0 && !safeGuard)
            {
                Logger.Error($"Trying to create a chainedpuzzle with invalid ID: {id}. Did you mean to have a safeguard?");
                return null;
            }
            else
                creationID = 4;

            return ChainedPuzzleManager.CreatePuzzleInstance(creationID, area, position, parent);
        }

        public static void ExecuteWardenEventsInList(List<WardenObjectiveEventData> events) 
        {
            if (events.Count == 0 || events == null)
                return;
            foreach (WardenObjectiveEventData eventData in events)
                WardenObjectiveManager.CheckAndExecuteEventsOnTrigger(eventData, eWardenObjectiveEventTrigger.None, true);
        }

        private void OnLevelCleanup()
        {
            s_reactorsInLevel.Clear();
            s_generatersPerZone.Clear();
            s_serialNumberToObject.Clear();
        }
    }
}
