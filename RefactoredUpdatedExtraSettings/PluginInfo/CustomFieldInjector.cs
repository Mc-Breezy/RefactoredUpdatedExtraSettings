using InjectLib.FieldInjection;
using LevelGeneration;

namespace RefactoredUpdatedExtraSettings.PluginInfo
{
    internal class CustomFieldInjector
    {
        public const string ReactorWaveNumber = "m_activeWaveNumber";
        public const string CustomGeneratorType = "m_generatorType";

        public static void InjectCustomFields() 
        {
#pragma warning disable CA1416 // Validate platform compatibility
            FieldInjector<LG_ComputerTerminal>.DefineManagedField<string>(ReactorWaveNumber);
            FieldInjector<LG_PowerGenerator_Core>.DefineManagedField<string>(CustomGeneratorType);
#pragma warning restore CA1416 // Validate platform compatibility
        }
    }
}
