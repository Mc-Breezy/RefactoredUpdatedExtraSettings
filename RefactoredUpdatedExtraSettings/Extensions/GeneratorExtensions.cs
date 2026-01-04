using GameData;
using InjectLib.FieldInjection;
using LevelGeneration;
using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;
using RefactoredUpdatedExtraSettings.Managers;

namespace RefactoredUpdatedExtraSettings.Extensions
{
    enum ECustomGeneratorType
    {
        None,
        ReactorGenerator
    }

    public static class GeneratorExtensions
    {
        public static void OnSyncStatusChanged(LG_PowerGenerator_Core core, pPowerGeneratorState state) 
        {
            if (!FieldInjector<LG_PowerGenerator_Core>.TryGetManagedField(core, CustomFieldInjector.CustomGeneratorType, out string generatorType))
                return;

            ECustomGeneratorType type = Enum.Parse<ECustomGeneratorType>(generatorType);
            switch (type)
            {
                case ECustomGeneratorType.None:
                    break;
                case ECustomGeneratorType.ReactorGenerator:
                    if (state.status != ePowerGeneratorStatus.Powered)
                        return;

                    (LG_WardenObjective_Reactor reactor, GeneralReactorEvent reactorEvent) tuple = ((LG_WardenObjective_Reactor, GeneralReactorEvent))GlobalLevelManager.GetRelatedObjects(core.m_serialNumber);
                    if (tuple.Equals(null))
                    {
                        Logger.Warning($"Connected information for {core.PublicName} and serial number: {core.m_serialNumber} was null");
                        return;
                    }
                    tuple.reactor.SolveReactorEvent(tuple.reactorEvent.EventsOnComplete);
                    Logger.Debug($"{core.PublicName} has been powered!");
                    break;
                default:
                    break;
            }
        }
        public static void SetupAsReactorGenerator(this LG_PowerGenerator_Core core, LG_WardenObjective_Reactor reactor, GeneralReactorEvent genEvent) 
        {
            ValueTuple<LG_WardenObjective_Reactor, GeneralReactorEvent> tuple = new(reactor, genEvent);
            GlobalLevelManager.AddRelatedObjects(core.m_serialNumber, tuple);
            core.SetCanTakePowerCell(true);
        }

        public static void SetupAsNonObjectiveGenerator(this LG_PowerGenerator_Core core, List<WardenObjectiveEventData> wardenEventsOnPower) 
        {

        }
    }
}
