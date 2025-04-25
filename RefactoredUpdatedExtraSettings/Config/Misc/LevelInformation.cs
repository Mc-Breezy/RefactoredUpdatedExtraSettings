namespace RefactoredUpdatedExtraSettings.ConfigFiles.Misc
{
    public class LevelInformation
    {
        public uint LevelID { get; set; }
        public string? InternalName { get; set; }
        public bool InternalEnabled { get; set; }

        public LevelInformation() 
        {
            LevelID = 0;
            InternalEnabled = false;
            InternalName = string.Empty;
        }
    }
}
