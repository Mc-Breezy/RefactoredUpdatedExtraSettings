using GameData;
using GTFO.API.JSON.Converters;
using Il2CppJsonNet.Linq;
using InjectLib.JsonNETInjection.Handler;
using System.Text.Json;

namespace RefactoredUpdatedExtraSettings.PluginInfo
{
    internal class EventDataHandler : Il2CppJsonReferenceTypeHandler<WardenObjectiveEventData>
    {
        private readonly static JsonSerializerOptions s_jsonOption;
        static EventDataHandler()
        {
            s_jsonOption = new JsonSerializerOptions(GTFO.API.JSON.JsonSerializer.DefaultSerializerSettings);
            s_jsonOption.IncludeFields = true;
            s_jsonOption.Converters.Add(new LocalizedTextConverter());
        }

        public override void OnRead(in Il2CppSystem.Object result, in JToken jToken)
        {
            var data = result.Cast<WardenObjectiveEventData>();
            if (Enum.IsDefined((ECustomWardenEventType)data.Type))
            {
                //var extData = GTFO.API.JSON.JsonSerializer.Deserialize<ExtendedWardenData>(jToken.ToString(), _JsonOption);
                //data.PushData(extData);
            }
        }
    }
}
