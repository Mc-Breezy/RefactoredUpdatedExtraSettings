using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;

namespace RefactoredUpdatedExtraSettings.Modules.EnemyCustomizations
{
    public class EnemyCustomizationConfig
    {
        public LevelInformation LevelInformation { get; set; }

        public List<EnemyCustomizations> EnemyCustomizations = new List<EnemyCustomizations>();
        public EnemyCustomizationConfig()
        {
            LevelInformation = new LevelInformation();
            EnemyCustomizations = new List<EnemyCustomizations>()
            {
                new EnemyCustomizations()
            };
        }
    }

    public class EnemyCustomizations
    {
        public uint EnemyID { get; set; }

        public bool PoisonousFogSphere { get; set; }
    }
}
