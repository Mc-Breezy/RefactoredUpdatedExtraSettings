using ChainedPuzzles;
using InjectLib.FieldInjection;
using LevelGeneration;
using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;
using RefactoredUpdatedExtraSettings.Managers;
using UnityEngine;

namespace RefactoredUpdatedExtraSettings.Extensions
{
    public enum ECustomCommandType : int
    {
        BEGINNING = 100,
        ReactorTerminalBackdoor,
        ENDING
    }

    public static class TerminalExtensions
    {
        private static Dictionary<ECustomCommandType, Action<LG_ComputerTerminal, string, string, string>> s_commandActionMap = new();

        public static void CleanUp() 
        {

        }

        public static void SetupAsReactorTerminalEvent(this LG_ComputerTerminal terminal,
            LG_WardenObjective_Reactor reactor, ReactorTerminalEvent eventInfo, bool isUplink) 
        {
            terminal.ConnectedReactor = reactor;
            Transform puzzleAlign = terminal.m_wardenObjectiveSecurityScanAlign;
            LG_Area sourceArea = terminal.SpawnNode.m_area;
            if (isUplink)
            {
            }
            else 
            {
                TerminalCommandInfo info = eventInfo.TerminalCommandInfo;
                ChainedPuzzleInstance startingPuzzle = GlobalLevelManager.CreateChainedPuzzle(sourceArea, puzzleAlign.position, puzzleAlign, info, safeGuard: true);
                ChainedPuzzleInstance midPuzzle = GlobalLevelManager.CreateChainedPuzzle(sourceArea, puzzleAlign.position, puzzleAlign, info);
                startingPuzzle.OnPuzzleSolved += (Action)(() => terminal.OnChainedPuzzleCompleteReactor(startingPuzzle, midPuzzle, eventInfo));
                //How do I know the command was used?
                terminal.m_chainPuzzleForWardenObjective = startingPuzzle;
                terminal.m_chainPuzzleMidWardenObjective = midPuzzle;
                terminal.m_command.AddCommand((TERM_Command)ECustomCommandType.ReactorTerminalBackdoor, info.TerminalCommand, info.CommandDescription, TERM_CommandRule.OnlyOnce);
            }
        }
        public static void EvaluateCustomCommand(this LG_ComputerTerminal terminal, TERM_Command cmd, string inputLine, string param1, string param2) 
        {
            ECustomCommandType customType = (ECustomCommandType)cmd;
            if (customType < ECustomCommandType.BEGINNING || customType > ECustomCommandType.ENDING) 
            {
                Logger.Debug($"Not a custom value: {(int)cmd}");
                return;
            }

            Logger.Debug($"Custom Command Found: {customType}");
            switch (customType)
            {
                case ECustomCommandType.ReactorTerminalBackdoor:
                    if (!terminal.ConnectedReactor) 
                    {
                        //terminal.m_command.AddOutput(TerminalLineType.Fail, "ERROR: NOT A VALID COMMAND\n");
                        Logger.Error("ReactorTerminalBackdoor command used but reactor was null?");
                        return;
                    }

                    if (!FieldInjector<LG_ComputerTerminal>.TryGetManagedField(terminal, CustomFieldInjector.ReactorWaveNumber, out string waveNumber))
                    {
                        Logger.Error("Could not find custom field!");
                        return;
                    }

                    if (!terminal.m_chainPuzzleForWardenObjective)
                    {
                        //terminal.m_command.AddOutput(TerminalLineType.Fail, "ERROR: NOT A VALID COMMAND\n");
                        Logger.Error("Chained puzzle was null! Was everything setup properly?");
                        return;
                    }

                    int wave = int.Parse(waveNumber);

                    if (wave != terminal.ConnectedReactor.m_currentWaveCount) 
                    {
                        Logger.Warning("Current wave number did not match!");
                        terminal.m_command.AddFinishingOutput(TerminalLineType.Warning, "//ERROR: OUT OF SEQUENCE", 2f);
                        if (wave > terminal.ConnectedReactor.m_currentWaveCount)
                            terminal.UnuseCommand((TERM_Command)customType);
                        return;
                    }

                    terminal.m_command.AddOutput(TerminalLineType.ProgressWait, "Preparing biometric scan", 1.5f);
                    terminal.m_command.AddFinishingOutput(TerminalLineType.Normal, "Biometric scan ready");
                    terminal.m_command.ActivateChainedPuzzleAfterQueue(terminal.m_chainPuzzleForWardenObjective);
                    Logger.Debug($"Running reactor backdoor");
                    break;
                default:
                    Logger.Warning($"No implementation for {(int)cmd} :(");
                    break;
            }
        }
        public static void AddCustomCommand(this LG_ComputerTerminal terminal) { } //Needed?
        public static void SetupNonObjectiveUplink(this LG_ComputerTerminal terminal) { }

        private static void OnChainedPuzzleCompleteReactor(this LG_ComputerTerminal terminal, ChainedPuzzleInstance startingPuzzle, ChainedPuzzleInstance midPuzzle, ReactorTerminalEvent info) 
        {
            if (!terminal.ConnectedReactor)
            {
                Logger.Error($"Connected Reactor for {terminal.PublicName} was null");
                return;
            }

            if (midPuzzle) 
            {
                midPuzzle.OnPuzzleSolved += (Action)(() => terminal.ConnectedReactor.SolveReactorEvent(info.EventsOnComplete));
                midPuzzle.AttemptInteract(eChainedPuzzleInteraction.Activate);
                return;
            }

            terminal.ConnectedReactor.SolveReactorEvent(info.EventsOnComplete);
        }

        public static void ActivateChainedPuzzleAfterQueue(this LG_ComputerTerminalCommandInterpreter interpreter, ChainedPuzzleInstance instance)
        {
            interpreter.OnEndOfQueue += (Action)(() => instance.AttemptInteract(eChainedPuzzleInteraction.Activate));
            Logger.Debug($"Starting chained puzzle on {interpreter.m_terminal.PublicName}");
        }

        private static void UnuseCommand(this LG_ComputerTerminal terminal, TERM_Command cmd) 
        {
            int usedCommandCount = terminal.m_stateReplicator.State.UsedCommands.Count;
            for (int i = 0; i < usedCommandCount; i++)
                if (terminal.m_stateReplicator.State.UsedCommands[i] == cmd)
                    terminal.m_stateReplicator.State.UsedCommands[i] = 0;
        }

        public static void AddFinishingOutput(this LG_ComputerTerminalCommandInterpreter interpreter, TerminalLineType lineType, string message, float time = 0)
        {
            interpreter.AddOutput(lineType, message, time);
            interpreter.AddOutputEmptyLine();
        }
    }
}
