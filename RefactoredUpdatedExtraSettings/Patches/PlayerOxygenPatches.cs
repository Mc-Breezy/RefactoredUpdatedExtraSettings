using AK;
using HarmonyLib;
using Player;
using RefactoredUpdatedExtraSettings.Extensions;
using RefactoredUpdatedExtraSettings.Managers;

namespace RefactoredUpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(PlayerAgent), nameof(PlayerAgent.Update))]
    internal class PlayerOxygenPatches
    {
        public static void Postfix(PlayerAgent __instance)
        {
            if (!__instance.IsLocallyOwned)
                return;

            __instance.UpdateOxygen();
        }
    }

    [HarmonyPatch(typeof(PLOC_Downed), nameof(PLOC_Downed.Exit))]
    internal class PLOC_Downed_Exit
    {
        public static void Postfix(PLOC_Downed __instance)
        {
            if (!__instance.m_owner.IsLocallyOwned)
                return;

            __instance.m_owner.OnLocalRevive();
        }
    }

    [HarmonyPatch(typeof(Interact_Revive), nameof(Interact_Revive.OnInteractorStateChanged))]
    internal class Interact_Revive_BlockInteraction
    {
        public static bool Prefix(PlayerAgent sourceAgent, Interact_Revive __instance)
        {
            if (!OxygenManager.Instance.IsActive)
            {
                __instance.SetBlocked(false);
                return true;
            }

            if (!sourceAgent)
            {
                __instance.SetBlocked(false);
                return true;
            }

            if (!sourceAgent.IsLocallyOwned)
            {
                __instance.SetBlocked(false);
                return true;
            }

            if (sourceAgent.CanRevivePlayer())
            {
                __instance.SetBlocked(false);
                return true;
            }
            else
            {
                sourceAgent.Sound.Post(EVENTS.BUTTONGENERICBLIPDENIED);
                GuiManager.InteractionLayer.SetTimedInteractionPrompt("Not enough oxygen to revive player", 1.4f);
                __instance.SetBlocked(true);
                return false;
            }
        }
    }
}
