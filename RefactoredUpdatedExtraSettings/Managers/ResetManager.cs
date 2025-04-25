using GTFO.API;
using HarmonyLib;
using SNetwork;

namespace RefactoredUpdatedExtraSettings.Managers
{
    public static class ResetManager
    {
        private static List<ICheckpointEvent> s_checkpointEvents = new List<ICheckpointEvent>();
        private static List<ICheckpointEvent> s_staticCheckpointEvents = new List<ICheckpointEvent>();

        public static void OnStartGame()
        {
            LevelAPI.OnLevelCleanup += ClearLists;
            OnCheckPointLoad.OnCheckpointReload += OnCheckpointReload;
            OnCheckPointSaved.OnCheckpointStored += OnCheckpointStored;
        }

        private static void ClearLists()
        {
            s_checkpointEvents.Clear();
        }

        public static void SubscribeToCheckpointEvent(ICheckpointEvent listener, bool isStatic = false) 
        {
            if (isStatic)
                s_staticCheckpointEvents.Add(listener);
            else
                s_checkpointEvents.Add(listener);
        }

        public static void OnCheckpointStored() 
        {
            foreach (ICheckpointEvent sEvent in s_staticCheckpointEvents)
                sEvent.OnCheckpointStored();

            if (s_checkpointEvents.Count == 0)
                return;

            foreach (ICheckpointEvent cEvent in s_checkpointEvents)
                cEvent.OnCheckpointStored();
        }
        public static void OnCheckpointReload() 
        {
            foreach (ICheckpointEvent sEvent in s_staticCheckpointEvents)
                sEvent.OnCheckpointReload();

            if (s_checkpointEvents.Count == 0)
                return;

            foreach (ICheckpointEvent cEvent in s_checkpointEvents)
                cEvent.OnCheckpointReload();
        }
    }

    [HarmonyPatch(typeof(CheckpointManager), nameof(CheckpointManager.ReloadCheckpoint))]
    public class OnCheckPointLoad
    {
        public static void Postfix()
        {
            if (!SNet.IsMaster)
                return;
            NetworkManager.RunNetworkVoid(NetworkManager.LoadCheckpointEvent, new Action(SyncInvoke), NetworkManager.DummyStruct);
            //SyncInvoke();
            //NetworkAPI.InvokeEvent(NetworkManager.LoadCheckpointEvent, NetworkManager.DummyStruct);
        }

        public static void SyncInvoke() => OnCheckpointReload?.Invoke();

        public static Action? OnCheckpointReload;
    }

    [HarmonyPatch(typeof(CheckpointManager), nameof(CheckpointManager.StoreCheckpoint))]
    public class OnCheckPointSaved
    {
        public static void Postfix()
        {
            if (!SNet.IsMaster)
                return;
            NetworkManager.RunNetworkVoid(NetworkManager.StoreCheckpointEvent, new Action(SyncInvoke), NetworkManager.DummyStruct);
            //SyncInvoke();
            //NetworkAPI.InvokeEvent(NetworkManager.StoreCheckpointEvent, NetworkManager.DummyStruct);
        }

        public static void SyncInvoke() => OnCheckpointStored?.Invoke();

        public static Action? OnCheckpointStored;
    }
}
