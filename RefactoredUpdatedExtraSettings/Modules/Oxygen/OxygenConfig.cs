using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;

namespace RefactoredUpdatedExtraSettings.Modules.Oxygen
{
    public class OxygenConfig
    {
        public LevelInformation LevelInformation { get; set; }
        public bool ScaleOffBPM { get; set; }
        public float StandardConsumption { get; set; }
        public float OxygenCap { get; set; }
        public float OxygenRelNeededForRevive { get; set; }
        public float StartingRelOxygen { get; set; }
        public bool ConsumeOxygenWhileDown { get; set; }
        public float OxygenConsumptionWhileDown { get; set; }

        public List<ZoneIndex> OxygenZones { get; set; }

        public OxygenConfig() 
        {
            LevelInformation = new LevelInformation();
            ScaleOffBPM = true;
            StandardConsumption = 0.01f;
            OxygenCap = 100f;
            OxygenRelNeededForRevive = 0.2f;
            StartingRelOxygen = 1.0f;
            ConsumeOxygenWhileDown = true;
            OxygenConsumptionWhileDown = 0.01f;
            OxygenZones = new List<ZoneIndex>();
        }
    }
}
