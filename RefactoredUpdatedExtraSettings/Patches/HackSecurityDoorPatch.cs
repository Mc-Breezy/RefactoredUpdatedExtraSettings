using ChainedPuzzles;
using HarmonyLib;
using LevelGeneration;

namespace RefactoredUpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_SecurityDoor_Locks), nameof(LG_SecurityDoor_Locks.SetupForChainedPuzzle))]
    internal class HackSecurityDoorPatch
    {
        public static Action<ChainedPuzzleInstance, LG_SecurityDoor_Locks>? OnChainedPuzzleSetup;

        public static void Postfix(ChainedPuzzleInstance puzzleToOpen, LG_SecurityDoor_Locks __instance)
        {
            OnChainedPuzzleSetup?.Invoke(puzzleToOpen, __instance);
        }
    }
}
