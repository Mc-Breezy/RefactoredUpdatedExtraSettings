using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;

namespace RefactoredUpdatedExtraSettings.Modules.HackDoor
{
    public class HackDoorConfig
    {
        public LevelInformation LevelInformation { get; set; }

        public List<HackdoorEntry> HackdoorEntries = new List<HackdoorEntry>();

        public HackDoorConfig()
        {
            LevelInformation = new LevelInformation();
            HackdoorEntries = new List<HackdoorEntry>()
            {
                new HackdoorEntry()
            };
        }
    }

    public class HackdoorEntry
    {
        public uint ChainedPuzzleID { get; set; }
        public uint SurvivalWaveSetting { get; set; }
        public uint SurvivalWavePopulation { get; set; }
        public bool SpawnEnemyWaveOnHackMiss { get; set; }
        public bool BypassSecurityScan { get; set; }

        public HackdoorEntry()
        {
            ChainedPuzzleID = 0;
            SurvivalWaveSetting = 0;
            SurvivalWavePopulation = 0;
            BypassSecurityScan = false;
            SpawnEnemyWaveOnHackMiss = false;
        }
    }
}
