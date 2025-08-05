using RefactoredUpdatedExtraSettings.ConfigFiles;

namespace RefactoredUpdatedExtraSettings.Modules.Oxygen
{
    public class OxygenConfigSetup : ConfigFileSetup<OxygenConfig>
    {
        /*
        public override void AddEntryToDictionary(OxygenConfig validEntry)
        {
            EnabledConfigs.Add(validEntry.LevelInformation.LevelID, validEntry);
        }
        */
        public OxygenConfigSetup(string name) 
        {
            Name = name;
        }
    }
}
