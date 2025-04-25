using BepInEx.Unity.IL2CPP.Utils.Collections;
using HarmonyLib;
using RefactoredUpdatedExtraSettings.Managers;
using RefactoredUpdatedExtraSettings.Modules.EnemyCustomizations;
using System.Collections;
using UnityEngine;

namespace RefactoredUpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(EAB_FogSphere), nameof(EAB_FogSphere.DoTrigger))]
    internal class CreatePoisonousFogSphereEAB
    {
        public static void Postfix(EAB_FogSphere __instance)
        {
            if (__instance.m_activeFogSpheres.Count == 0 || !EnemyCustomizationsConfigSetup.HasEntry())
                return;

            EnemyCustomizations customization = EnemyCustomizationsConfigSetup.GetCustomization(__instance.m_owner.EnemyDataID);

            if (customization == null || !customization.PoisonousFogSphere)
                return;

            for (int i = 0; i < __instance.m_activeFogSpheres.Count; i++)
            {
                FogSphereHandler handler = __instance.m_activeFogSpheres[i];
                if (!handler.IsPlaying)
                    continue;

                EV_Sphere evSphere = GlobalLevelManager.CreateEVSphere(handler.transform.position, true, 1, eEffectVolumeContents.Health, new(handler.m_rangeMin, handler.m_rangeMax), eEffectVolumeModification.Inflict, 1);
                CoroutineManager.StartCoroutine(DestroyVolumeAfterDelay(13.5f, evSphere).WrapToIl2Cpp());
                Logger.Debug("Creating poisonous fog sphere!");
            }
        }

        private static IEnumerator DestroyVolumeAfterDelay(float delay, EV_Sphere evSphere)
        {
            yield return new WaitForSeconds(delay);
            EffectVolumeManager.UnregisterVolume(evSphere);
            evSphere = null;
            Logger.Debug($"Destroy volume after {delay}");
        }
    }
}
