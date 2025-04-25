using GameData;
using RefactoredUpdatedExtraSettings.PluginInfo;
using System.Text.Json.Serialization;

namespace RefactoredUpdatedExtraSettings.ConfigFiles.Misc
{
    public class SubReactorEventInfo
    {
        [JsonIgnore]
        public ReactorEventConverter.TypeDiscriminator Type {  get; set; }
        public ZoneIndex ZoneInfo { get; set; }

        public SubReactorEventInfo() 
        {
                        ZoneInfo = new ZoneIndex() 
            {
                Zone = eLocalZoneIndex.Zone_0,
                Dimension = eDimensionIndex.Reality,
                Layer = LevelGeneration.LG_LayerType.MainLayer
            };
        }
    }

    public class ReactorTerminalEvent : SubReactorEventInfo
    {
        public TerminalCommandInfo TerminalCommandInfo { get; set; }
        public UplinkInfo UplinkInfo { get; set; }
        public List<WardenObjectiveEventData> EventsOnComplete { get; set; }

        public ReactorTerminalEvent() 
        {
            Type = ReactorEventConverter.TypeDiscriminator.ReactorTerminalEvent;
            ZoneInfo = new ZoneIndex() 
            {
                Zone = eLocalZoneIndex.Zone_0,
                Dimension = eDimensionIndex.Reality,
                Layer = LevelGeneration.LG_LayerType.MainLayer
            };
            EventsOnComplete = new List<WardenObjectiveEventData>();
            TerminalCommandInfo = new TerminalCommandInfo()
            {
                CommandDescription = new Localization.LocalizedText()
            };
            UplinkInfo = new UplinkInfo();
        }
    }

    public class GeneralReactorEvent : SubReactorEventInfo
    {
        public bool IsHSUExtraction { get; set; }
        public List<WardenObjectiveEventData> EventsOnComplete { get; set; }
        public GeneralReactorEvent()
        {
            Type = ReactorEventConverter.TypeDiscriminator.GeneralReactorEvent;
            IsHSUExtraction = false;
            ZoneInfo = new ZoneIndex()
            {
                Zone = eLocalZoneIndex.Zone_0,
                Dimension = eDimensionIndex.Reality,
                Layer = LevelGeneration.LG_LayerType.MainLayer
            };
            EventsOnComplete = new List<WardenObjectiveEventData>();
        }
    }
}
