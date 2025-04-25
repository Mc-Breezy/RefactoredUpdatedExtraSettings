using GTFO.API;
using RefactoredUpdatedExtraSettings.Modules.EnvironmentHazards.TentacleTrap;
using UnityEngine;

namespace RefactoredUpdatedExtraSettings.PluginInfo
{
    public static class CustomAssetSetup
    {
        public static void SetupCustomAssets()
        {
            AssetAPI.GetLoadedAsset<GameObject>("Assets/RecoveryPrefabs/Hazards/TentacleTrap.prefab").AddComponent<TentacleTrapEnemy>();
            Logger.Debug("Setting up custom assets");
        }
    }
}
