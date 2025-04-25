using HarmonyLib;
using Player;

namespace RefactoredUpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(PlayerAgent), nameof(PlayerAgent.ReceiveModification))]
    internal class PlayerAgent_ReceiveModification_PF
    {
        public static void Postfix(EV_ModificationData data, PlayerAgent __instance) 
        {
            if (data.health == 0.0)
                return;

            __instance.Damage.NoAirDamage(data.health);
        }
    }
}
