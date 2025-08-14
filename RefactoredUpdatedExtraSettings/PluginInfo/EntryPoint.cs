using BepInEx;
using BepInEx.Unity.IL2CPP;
using GTFO.API;
using GTFO.API.JSON.Converters;
using HarmonyLib;
using InjectLib.JsonNETInjection;
using MTFO.Managers;
using RefactoredUpdatedExtraSettings.Managers;
using System.Text.Json;

#nullable disable

namespace RefactoredUpdatedExtraSettings.PluginInfo
{
    [BepInPlugin("com.Breeze.RefactoredExtraSettings", "RefactoredExtraSettings", "0.0.1")]
    [BepInDependency("GTFO.InjectLib", BepInDependency.DependencyFlags.HardDependency)]
    [BepInProcess("GTFO.exe")]
    internal class EntryPoint : BasePlugin
    {
        public static readonly string FilePath = Path.Combine(ConfigManager.CustomPath, "ExtraSettings");
        public static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions()
        {
            ReadCommentHandling = JsonCommentHandling.Skip,
            PropertyNameCaseInsensitive = true,
            IncludeFields = true,
            AllowTrailingCommas = true,
            WriteIndented = true,
            Converters = {
                new LocalizedTextConverter(), 
                new Vector3Converter(), 
                new Vector2Converter(), 
                new ColorConverter(), 
                new ReactorEventConverter(),
            }
        };
        public static readonly JsonSerializerOptions LocalizedOptions = new JsonSerializerOptions()
        {
            ReadCommentHandling = JsonCommentHandling.Skip,
            PropertyNameCaseInsensitive = true,
            IncludeFields = true,
            AllowTrailingCommas = true,
            WriteIndented = true,
            Converters = {
                new LocalizedTextConverter(),
                new Vector3Converter(),
                new Vector2Converter(),
                new ColorConverter(),
            }
        };

        const string GUID = "RefactoredExtraSettings";

        private Harmony _harmony;
        public override void Load()
        {
            if (!Directory.Exists(FilePath))
                Directory.CreateDirectory(FilePath);

            Logger.SetLogSource(Log);
            _harmony = new Harmony(GUID);
            _harmony.PatchAll();

            CustomEnumsHandler.Inject();
            IL2CppClassRegister.Inject();
            //JsonInjector.SetConverter(new EventTypeConverter());
            //JsonInjector.AddHandler(new ItemDataHandler());

            LoadConfigFiles();
            CreateManagers();
            AssetAPI.OnAssetBundlesLoaded += AssetAPI_OnAssetBundlesLoaded;

            Logger.Debug("Loading Refactored Updated Extra Settings :)");
        }

        private void AssetAPI_OnAssetBundlesLoaded()
        {
            CustomFieldInjector.InjectCustomFields();
            CustomUIManager.SetupAllCustomComponents();
            CustomAssetSetup.SetupCustomAssets();
        }

        private void CreateManagers() 
        {
            _ = new HackDoorSetupManager();
            _ = new GlobalLevelManager();
            _ = new OxygenManager();
            NetworkManager.RegisterEvents();
            ResetManager.OnStartGame();
            ActionsManager.SetupActions();
        }

        private static void LoadConfigFiles() 
        {
            foreach (var loader in ConfigInstances.ConfigFiles)
                loader.LoadConfigFile();
        }
    }
}
