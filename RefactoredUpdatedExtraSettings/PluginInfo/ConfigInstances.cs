using RefactoredUpdatedExtraSettings.ConfigFiles;
using HackDoorSetup = RefactoredUpdatedExtraSettings.Modules.HackDoor.HackdoorConfigSetup;
using ReactorEventsSetup = RefactoredUpdatedExtraSettings.Modules.ReactorEvents.ReactorEventConfigSetup;
using OxygenSetup = RefactoredUpdatedExtraSettings.Modules.Oxygen.OxygenConfigSetup;
using EnemyCustomization = RefactoredUpdatedExtraSettings.Modules.EnemyCustomizations.EnemyCustomizationsConfigSetup;

namespace RefactoredUpdatedExtraSettings.PluginInfo
{
    internal class ConfigInstances
    {
        public static List<IConfigLoader> ConfigFiles = new()
        {
            new HackDoorSetup("HackSecurityDoor.json"),
            new ReactorEventsSetup("ReactorEvents.json"),
            new OxygenSetup("Oxygen.json"),
            new EnemyCustomization("EnemyCustomizations.json")
        };
    }
}
