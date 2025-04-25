using LevelGeneration;
using Localization;

namespace RefactoredUpdatedExtraSettings.ConfigFiles.Misc
{
    public class TerminalCommandInfo
    {
        public string TerminalCommand { get; set; }
        public LocalizedText CommandDescription { get; set; }
        public uint ChainedPuzzleID { get; set; }
        public uint ChainedPuzzleMidID { get; set; }
        public TERM_Command TerminalCommandSlot { get; set; }
        public string TerminalGatherDownloadText { get; set; }
        public string TerminalGatherDownloadCompleteText { get; set; }
        public float DownloadTime { get; set; }

        public TerminalCommandInfo() 
        {
            TerminalCommand = string.Empty;
            CommandDescription = null;
            ChainedPuzzleID = 0;
            ChainedPuzzleMidID = 0;
            TerminalCommandSlot = TERM_Command.UniqueCommand1;
            TerminalGatherDownloadText = string.Empty;
            TerminalGatherDownloadCompleteText = string.Empty;
            DownloadTime = 0;
        }
    }
}
