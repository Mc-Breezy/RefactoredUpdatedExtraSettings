using LevelGeneration;
using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;

namespace RefactoredUpdatedExtraSettings.Modules.ReactorEvents
{
    public class ReactorEventsConfig
    {
        public LevelInformation LevelInformation { get; set; }
        public List<ReactorLocation>? ReactorLocations = new List<ReactorLocation>() { new ReactorLocation() };

        public ReactorEventsConfig()
        {
            LevelInformation = new LevelInformation();
        }
    }

    public class ReactorLocation
    {
        public Dictionary<int, ReactorEvent> ReactorEvents = new() { { 1, new ReactorEvent() } };
        public ZoneIndex ReactorZone { get; set; }

        public bool WillMalfunction { get; set; }
        public float ReactorMalfunctionTimer { get; set; }
        //public bool UseTemperature;

        public ReactorEvent? GetReactorEvent(int index) 
            => ReactorEvents[index];

        public ReactorLocation()
        {
            ReactorZone = new ZoneIndex();
            WillMalfunction = false;
            ReactorMalfunctionTimer = 0;
            //UseTemperature = false;
        }
    }

    public class ReactorEvent
    {
        public bool AutoVerify { get; set; }
        public bool ExplodeOnVerifyFail { get; set; }
        public bool GoToCustomState { get; set; }
        public eReactorInteraction TargetState { get; set; }
        public string GUIMessage { get; set; }
        public string MalfunctionGUI { get; set; }
        public string CompletedObjectiveMessage { get; set; }
        public int AmountNeeded { get; set; }
        public List<SubReactorEventInfo> VerifyConditions { get; set; }
        //public List<SubReactorEventInfo> VerifyConditions = new List<SubReactorEventInfo>() { new ReactorTerminalEvent(), new GeneralReactorEvent()};

        public ReactorEvent()
        {
            AutoVerify = false;
            ExplodeOnVerifyFail = false;
            GoToCustomState = false;
            TargetState = eReactorInteraction.Finish_startup;
            AmountNeeded = -1;
            GUIMessage = "This is a reactor message";
            MalfunctionGUI = "This is a reactor malfunction :o";
            CompletedObjectiveMessage = "You completed this objective :)";
            VerifyConditions = new List<SubReactorEventInfo>()
            {
                new ReactorTerminalEvent(),
                new GeneralReactorEvent()
            };
        }
    }
}
