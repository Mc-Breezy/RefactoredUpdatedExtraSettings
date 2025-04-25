using GameData;
using Il2CppInterop.Runtime.Injection;

namespace RefactoredUpdatedExtraSettings.PluginInfo
{
    internal class CustomEnumsHandler
    {
        private static Dictionary<string, object> _customEvents = new Dictionary<string, object>();

        public static void Inject() 
        {
            RegisterEvents();
            EnumInjector.InjectEnumValues<eWardenObjectiveEventType>(_customEvents);
            Logger.Debug("Injecting Enums");
        }

        private static void RegisterEvents() 
        {
            foreach (ECustomWardenEventType type in Enum.GetValues<ECustomWardenEventType>())
                _customEvents.Add(type.ToString(), (int)type);
        }
    }

    public enum ECustomWardenEventType
    {
        ToggleZonePower = 50, //Implement
        ActivatePortal, //Implement
        BlindPlayer, //Implement
        StopPlayerMovement, //Implement
        WarpSinglePlayer, //Implement
        CreateNavMarker, //Implement
        AddLogToTerminal, //Implement
        LockSecurityDoor, //Implement
        CleanupEnemiesInZone, //Implement
        AddTimeToTimedExpedition, //Implement
        ToggleCameraShake, //Implement
        ToggleFakeEndScreen, //Implement
        InstantLoss, //Implement
        ProperSubtitle, //Implement
        ProperSubObjective, //Implement
        ToggleTerminalCommand, //Implement
        EditPlayerInventory, //Implement
        ChangeSecurityDoorAlarm, //Implement
        TurnOffLightsInDimension, //Implement
        LoopEvents, //Implement
        DisplayLocalWardenIntel, //Implement
        ActivateSecurityScan, //Implement
        ForceCharacterDialogue, //Implement
        ToggleZoneGasLeak, //Implement
        ShowHallucination //Implement
    }
}
