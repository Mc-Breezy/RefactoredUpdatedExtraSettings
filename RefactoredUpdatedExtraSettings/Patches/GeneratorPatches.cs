using HarmonyLib;
using LevelGeneration;
using RefactoredUpdatedExtraSettings.Extensions;
using RefactoredUpdatedExtraSettings.Managers;

namespace RefactoredUpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_PowerGenerator_Core), nameof(LG_PowerGenerator_Core.Setup))]
    [HarmonyAfter]
    internal class GeneratorPatches
    {
        public static void Postfix(LG_PowerGenerator_Core __instance)
            => GlobalLevelManager.SortGenerator(__instance);
    }

    [HarmonyPatch(typeof(LG_PowerGenerator_Core), nameof(LG_PowerGenerator_Core.SyncStatusChanged))]
    internal class GeneratorCore_SyncStateChange_PF
    {
        public static void Postfix(LG_PowerGenerator_Core __instance, pPowerGeneratorState state) 
            => GeneratorExtensions.OnSyncStatusChanged(__instance, state);
    }
}
