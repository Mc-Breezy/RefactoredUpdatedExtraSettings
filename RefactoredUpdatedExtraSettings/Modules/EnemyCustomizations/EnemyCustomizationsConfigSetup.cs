using RefactoredUpdatedExtraSettings.ConfigFiles;

namespace RefactoredUpdatedExtraSettings.Modules.EnemyCustomizations
{
    public class EnemyCustomizationsConfigSetup : ConfigFileSetup<EnemyCustomizationConfig, EnemyCustomizations>
    {
        public EnemyCustomizationsConfigSetup(string name)
        {
            Name = name;
        }

        public override void AddEntryToDictionary(EnemyCustomizationConfig validEntry)
        {
            EnabledConfigs.Add(validEntry.LevelInformation.LevelID, validEntry.EnemyCustomizations);
        }

        public static EnemyCustomizations GetCustomization(uint enemyID)
        {
            if (!HasEntry())
            {
                Logger.Warning("No entry found for this level");
                return null;
            }

            List<EnemyCustomizations> customizations = GetCurrentValidEntry();
            for (int i = 0; i < customizations.Count; i++)
            {
                if (customizations[i].EnemyID != enemyID)
                    continue;
                return customizations[i];
            }

            return null;
        }
    }
}
