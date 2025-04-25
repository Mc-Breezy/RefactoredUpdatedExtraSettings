using HarmonyLib;
using LevelGeneration;
using RefactoredUpdatedExtraSettings.Extensions;
using RefactoredUpdatedExtraSettings.Managers;
using RefactoredUpdatedExtraSettings.Modules.ReactorEvents;

namespace RefactoredUpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_WardenObjective_Reactor), nameof(LG_WardenObjective_Reactor.OnBuildDone))]
    internal class ReactorEventsPatch
    {
        public static Action<LG_WardenObjective_Reactor>? OnReactorBuildDone;
        public static void Prefix(LG_WardenObjective_Reactor __instance)
        {
            if (!__instance.m_chainedPuzzleAlignMidObjective)
                __instance.m_chainedPuzzleAlignMidObjective = __instance.m_chainedPuzzleAlign;
        }

        public static void Postfix(LG_WardenObjective_Reactor __instance)
        {
            ZoneIndex index = new ZoneIndex(__instance.SpawnNode.m_dimension.DimensionIndex, __instance.OriginLayer, __instance.m_reactorArea.m_zone.LocalIndex);
            GlobalLevelManager.AddReactor(index, __instance);
            OnReactorBuildDone?.Invoke(__instance);
        }


        public static void ReactorEventSetup(LG_WardenObjective_Reactor reactor) 
        {
            if (!ReactorEventConfigSetup.HasEntry())
                return;

            List<ReactorLocation> locations = ReactorEventConfigSetup.GetCurrentValidEntry();
            for (int i = 0; i < locations.Count; i++)
            {
                ZoneIndex reactorToCompare = reactor.GetZoneIndex();
                if (!locations[i].ReactorZone.Equals(reactorToCompare))
                    continue;

                Logger.Debug("Setting up reactor events script");
                reactor.gameObject.AddComponent<ReactorEventScript>().Setup(reactor, locations[i]);
            }
        }
    }
}
