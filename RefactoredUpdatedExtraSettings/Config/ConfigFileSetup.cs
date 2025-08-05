using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;
using System.Reflection;
using System.Text.Json;

namespace RefactoredUpdatedExtraSettings.ConfigFiles
{
    public interface IConfigLoader
    {
        public void LoadConfigFile();
    }

    public abstract class ConfigFileSetup<T> : IConfigLoader
        where T : class, new()
    {
        public static Dictionary<uint, T>? EnabledConfigs { get; private set; }
        protected string? Name { get; set; }
        protected List<T>? _configFiles;

        public virtual void Load()
        {
            Name ??= string.Empty;

            string jsonPath = Path.Combine(EntryPoint.FilePath, Name);

            Logger.Debug($"Checking if {Name} exists");

            if (File.Exists(jsonPath))
            {
                _configFiles = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(jsonPath), EntryPoint.SerializerOptions);
                Logger.Debug($"Successfully deserialized {Name} of type: {typeof(T)}");
            }
            else
                CreateFile(jsonPath);

            EvaluateEnabledConfigs();
        }

        public virtual void CreateFile(string filePath)
        {
            try
            {
                _configFiles = new List<T>()
                {
                    new ()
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

        public virtual void EvaluateEnabledConfigs()
        {
            EnabledConfigs = new();

            if (_configFiles.Count == 0)
                return;

            for (int i = 0; i < _configFiles.Count; i++)
            {
                T config = _configFiles[i];

                PropertyInfo? levelInfoProperty = typeof(T).GetProperty("LevelInformation");

                if (levelInfoProperty == null)
                {
                    Logger.Error($"Could not find LevelInformation for entry {i}");
                    continue;
                }

                if (levelInfoProperty.GetValue(config) is not LevelInformation levelInfo)
                {
                    Logger.Error($"LevelInformation is null for entry {i}");
                    continue;
                }

                if (levelInfo.InternalEnabled)
                    AddEntryToDictionary(config, levelInfo.LevelID);
            }
        }

        public static bool HasEntry(uint levelID) => EnabledConfigs.ContainsKey(levelID);

        public static bool HasEntry() => EnabledConfigs.ContainsKey(RundownManager.ActiveExpedition.LevelLayoutData);

        public static T GetCurrentValidEntry()
        {
            if (!HasEntry())
            {
                Logger.Warning("Could not find valid entry");
                return new T();
            }

            uint mainLayoutID = RundownManager.ActiveExpedition.LevelLayoutData;
            T validEntry = EnabledConfigs[mainLayoutID];
            if (validEntry == null)
            {
                Logger.Warning("Valid entry was null");
                return new T();
            }

            return validEntry;
        }

        public virtual void AddEntryToDictionary(T validEntry, uint levelID)
        {
            EnabledConfigs.Add(levelID, validEntry);
        }

        public void LoadConfigFile() => Load();
    }

    public abstract class ConfigFileSetup<T, U> : IConfigLoader
        where T : class, new() 
        where U : class, new()
    {
        public static Dictionary<uint, List<U>>? EnabledConfigs { get; private set; }
        protected string? Name { get; set; }
        protected List<T>? _configFiles;

        public virtual void Load() 
        {
            Name ??= string.Empty;

            string jsonPath = Path.Combine(EntryPoint.FilePath, Name);

            Logger.Debug($"Checking if {Name} exists");

            if (File.Exists(jsonPath))
            {
                _configFiles = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(jsonPath), EntryPoint.SerializerOptions);
                Logger.Debug($"Successfully deserialized {Name} of type: {typeof(T)}");
            }
            else
                CreateFile(jsonPath);

            EvaluateEnabledConfigs();
        }

        public virtual void CreateFile(string filePath) 
        {
            try
            {
                _configFiles = new List<T>()
                {
                    new ()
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

        public virtual void EvaluateEnabledConfigs() 
        {
            EnabledConfigs = new();

            if (_configFiles.Count == 0)
                return;

            for (int i = 0; i < _configFiles.Count; i++)
            {
                T config = _configFiles[i];

                PropertyInfo levelInfoProperty = typeof(T).GetProperty("LevelInformation");

                if (levelInfoProperty == null)
                {
                    Logger.Error($"Could not find LevelInformation for entry {i}");
                    continue;
                }

                if (levelInfoProperty.GetValue(config) is not LevelInformation levelInfo)
                {
                    Logger.Error($"LevelInformation is null for entry {i}");
                    continue;
                }

                if (levelInfo.InternalEnabled)
                    AddEntryToDictionary(config);
            }
        }

        public static bool HasEntry(uint levelID) => EnabledConfigs.ContainsKey(levelID);

        public static bool HasEntry() => EnabledConfigs.ContainsKey(RundownManager.ActiveExpedition.LevelLayoutData);

        public static List<U> GetCurrentValidEntry() 
        {
            if (!HasEntry()) 
            {
                Logger.Warning("Could not find valid entry");
                return new List<U>();
            }

            uint mainLayoutID = RundownManager.ActiveExpedition.LevelLayoutData;
            List<U> validEntry = EnabledConfigs[mainLayoutID];
            if (validEntry == null) 
            {
                Logger.Warning("Valid entry was null");
                return new List<U>();
            }

            return validEntry;
        }

        public abstract void AddEntryToDictionary(T validEntry);

        public void LoadConfigFile() => Load();
    }
}
