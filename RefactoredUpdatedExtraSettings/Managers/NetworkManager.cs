using GTFO.API;
using RefactoredUpdatedExtraSettings.Config.Misc;
using SNetwork;

namespace RefactoredUpdatedExtraSettings.Managers
{
    public static class NetworkManager
    {
        public static readonly Dummy DummyStruct = new ();

        public static int RandomInt { get; private set; }
        public static float RandomFloat { get; private set; }

        public const string LoadCheckpointEvent = "SyncCheckpointLoad";
        public const string StoreCheckpointEvent = "SyncCheckpointStore";
        public const string GenerateRandomInt = "GenerateInteger";
        public const string GenerateRandomFloat = "GenerateFloat";
        public struct Dummy { }

        private static Random Random => new Random ();

        public static void RegisterEvents() 
        {
            NetworkAPI.RegisterEvent<Dummy>(LoadCheckpointEvent, (sender, packet) => OnCheckPointLoad.SyncInvoke());
            NetworkAPI.RegisterEvent<Dummy>(StoreCheckpointEvent, (sender, packet) => OnCheckPointSaved.SyncInvoke());
            NetworkAPI.RegisterEvent<int>(GenerateRandomInt, (sender, packet) => ReceiveInt(packet));
            NetworkAPI.RegisterEvent<float>(GenerateRandomFloat, (sender, packet) => ReceiveFloat(packet));

            Logger.Debug("Registered Network Events");
        }

        public static void RunNetworkVoid<T>(string networkEvent, Action localVoid, T payload, bool runLocal = true) where T : struct
        {
            if (runLocal)
                localVoid?.Invoke();

            NetworkAPI.InvokeEvent(networkEvent, payload);
            Logger.Debug($"Running network void with event tag: {networkEvent} | Run Locally: {runLocal} | Type: {typeof(T)}");
        }
        public static void RunNetworkVoid<T>(string networkEvent, Action<T> localVoid, T payload, bool runLocal = true) where T : struct
        {
            if (runLocal)
                localVoid?.Invoke(payload);

            NetworkAPI.InvokeEvent(networkEvent, payload);
            Logger.Debug($"Running network void with event tag: {networkEvent} | Run Locally: {runLocal} | Type: {typeof(T)}");
        }
        public static int GenerateRandomNumber(int min, int max)
        {
            if (!SNet.IsMaster)
                return 0;
            RandomInt = Random.Next(min, max);
            NetworkAPI.InvokeEvent(GenerateRandomInt, RandomInt);
            Logger.Debug($"Generating a random int between {min} and {max}. Result: {RandomInt}");
            return RandomInt;
        }
        public static float GenerateRandomNumber(float min, float max)
        {
            if (!SNet.IsMaster)
                return 0;
            RandomFloat = UnityEngine.Random.Range(min, max);
            NetworkAPI.InvokeEvent(GenerateRandomFloat, RandomFloat);
            Logger.Debug($"Generating a random float between {min} and {max}. Result: {RandomFloat}");
            return RandomFloat;
        }
        public static uint GetRandomID(List<WeightedItem> items)
        {
            if (!SNet.IsMaster)
                return 0;
            float totalWeight = items.Sum(x => x.Weight);
            float randomValue = (float)Random.NextDouble() * totalWeight;
            float cumulativeWeight = 0;

            foreach (WeightedItem wItem in items)
            {
                cumulativeWeight += wItem.Weight;
                if (randomValue <= cumulativeWeight)
                {
                    RandomInt = (int)wItem.PuzzleID;
                    RunNetworkVoid(GenerateRandomInt, new Action<int>(ReceiveInt), RandomInt, false);
                    return (uint)RandomInt;
                }
            }

            RandomInt = 0;
            return 0;
        }

        public static void ReceiveInt(int value)
        {
            RandomInt = value;
            Logger.Debug($"Receiving synced random integer: {value}");
        }
        public static void ReceiveFloat(float value)
        {
            RandomFloat = value;
            Logger.Debug($"Receiving synced random float: {value}");
        }
    }
}
