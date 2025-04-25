using HarmonyLib;
using LevelGeneration;
using RefactoredUpdatedExtraSettings.Extensions;

namespace RefactoredUpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_ComputerTerminalCommandInterpreter), nameof(LG_ComputerTerminalCommandInterpreter.ReceiveCommand))]
    internal class CommandInterpreter_RC_PF
    {
        public static void Postfix(TERM_Command cmd, string inputLine, string param1, string param2, LG_ComputerTerminalCommandInterpreter __instance)
            => __instance.m_terminal.EvaluateCustomCommand(cmd, inputLine, param1, param2);
    }
}
