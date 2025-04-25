using GameData;
using LevelGeneration;
using RefactoredUpdatedExtraSettings.Modules.ReactorEvents;

namespace RefactoredUpdatedExtraSettings.Extensions
{
    public static class ReactorExtensions
    {
        public static ZoneIndex GetZoneIndex(this LG_WardenObjective_Reactor reactor) 
        {
            return new ZoneIndex(reactor.SpawnNode.m_dimension.DimensionIndex, 
                reactor.OriginLayer, 
                reactor.m_reactorArea.m_zone.LocalIndex);
        }

        public static void SolveReactorEvent(this LG_WardenObjective_Reactor reactor, List<WardenObjectiveEventData> eventsToExecute)
        {
            ReactorEventScript eventScript = reactor.GetComponent<ReactorEventScript>();
            if (!eventScript) 
            {
                Logger.Error("Reactor does not have event script but SolveReactorEvent was called!");
                return;
            }

            eventScript.OnReactorEventCompleted(eventsToExecute);
        }
    }
}
