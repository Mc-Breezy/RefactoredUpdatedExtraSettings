using RefactoredUpdatedExtraSettings.ConfigFiles;

namespace RefactoredUpdatedExtraSettings.Modules.HackDoor
{
    public class HackdoorConfigSetup : ConfigFileSetup<HackDoorConfig, HackdoorEntry>//, IConfigLoader
    {
        //public static Dictionary<uint, List<HackdoorEntry>>? Entries;

        //public static bool HasEntry(uint mainLevelLayout) => Entries.Count > 0 ? Entries.ContainsKey(mainLevelLayout) : false;
        /*
        public override void CreateFile(string filePath)
        {
            try
            {
                _configFiles = new List<HackDoorConfig>()
                {
                new HackDoorConfig()
                };

                string jsonOutput = JsonSerializer.Serialize(_configFiles, EntryPoint.SerializerOptions);
                File.WriteAllText(filePath, jsonOutput);
                Logger.Warning($"{Name} did not exist so it was created :)");
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
            }
        }

        public override void EvaluateEnabledConfigs()
        {
            EnabledConfig = new Dictionary<uint, List<HackdoorEntry>>();

            for (int i = 0; i < _configFiles.Count; i++)
                if (_configFiles[i].LevelInformation.InternalEnabled)
                    EnabledConfig.Add(_configFiles[i].LevelInformation.LevelID, _configFiles[i].HackdoorEntries);

            Entries = EnabledConfig;
        }
        
        public void LoadConfigFile()
        {
            Entries = new Dictionary<uint, List<HackdoorEntry>>();
            base.Load();
            Entries = EnabledConfig;
        }
        */
        public override void AddEntryToDictionary(HackDoorConfig validEntry)
        {
            EnabledConfigs.Add(validEntry.LevelInformation.LevelID, validEntry.HackdoorEntries);
            //Entries = EnabledConfig;
            //ValidEntries = EnabledConfigs;
        }

        public HackdoorConfigSetup(string name)
        {
            Name = name;
        }
    }
}
