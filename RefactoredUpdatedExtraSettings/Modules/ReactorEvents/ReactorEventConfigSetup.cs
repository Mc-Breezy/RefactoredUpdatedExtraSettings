using RefactoredUpdatedExtraSettings.ConfigFiles;
using RefactoredUpdatedExtraSettings.PluginInfo;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace RefactoredUpdatedExtraSettings.Modules.ReactorEvents
{
#nullable disable
    public class ReactorEventConfigSetup : ConfigFileSetup<ReactorEventsConfig, ReactorLocation>
    {
        /*
        public override void CreateFile(string filePath)
        {
            try
            {
                _configFiles = new()
                {
                    new ()
                    {
                        ReactorLocations = new List<ReactorLocation>()
                        {
                            new ReactorLocation()
                            {
                                ReactorEvents = new List<ReactorEvent>()
                                {
                                    new ReactorEvent()
                                    {
                                        VerifyConditions = new List<Misc.SubReactorEventInfo>()
                                        {
                                            new Misc.ReactorTerminalEvent(),
                                            new Misc.GeneralReactorEvent()
                                        }
                                    }
                                }
                            }
                        }
                    }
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
        */
        public override void AddEntryToDictionary(ReactorEventsConfig validEntry)
        {
            if (validEntry == null)
                throw new ArgumentNullException($"Did not get a valid entry of type {typeof(ReactorEventsConfig)}");

            EnabledConfigs.Add(validEntry.LevelInformation.LevelID, validEntry.ReactorLocations);
        }

        public ReactorEventConfigSetup(string name)
        {
            Name = name;
        }
    }
}
