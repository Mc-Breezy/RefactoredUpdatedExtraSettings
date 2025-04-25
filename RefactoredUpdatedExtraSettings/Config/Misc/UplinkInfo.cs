using GameData;

namespace RefactoredUpdatedExtraSettings.ConfigFiles.Misc
{
    public class UplinkInfo
    {
        public uint ChainedPuzzleToStart { get; set; }
        public uint NumberOfRounds { get; set; }
        public bool IsCorrupted { get; set; }
        public bool RandomReceiver { get; set; }
        public ZoneIndex ReceiverZone { get; set; }
        public List<GenericEnemyWaveData> EnemyWaveDatas { get; set; }

        public UplinkInfo() 
        {
            EnemyWaveDatas = new List<GenericEnemyWaveData>();
            ReceiverZone = new ZoneIndex();
            ChainedPuzzleToStart = 0;
            NumberOfRounds = 0;
            IsCorrupted = false;
            RandomReceiver = false;
        }
    }
}
