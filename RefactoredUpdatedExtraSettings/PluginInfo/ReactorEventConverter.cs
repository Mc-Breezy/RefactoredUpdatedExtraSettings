using RefactoredUpdatedExtraSettings.ConfigFiles.Misc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RefactoredUpdatedExtraSettings.PluginInfo
{
    public class ReactorEventConverter : JsonConverter<SubReactorEventInfo>
    {
        public enum TypeDiscriminator
        {
            ReactorTerminalEvent,
            GeneralReactorEvent
        }

        public override bool CanConvert(Type typeToConvert) =>
            typeof(SubReactorEventInfo).IsAssignableFrom(typeToConvert);

        public override SubReactorEventInfo? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            Logger.Warning("Reading an object");

            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException();
            }

            if (!reader.Read()
                    || reader.TokenType != JsonTokenType.PropertyName
                    || reader.GetString() != "TypeDiscriminator")
            {
                throw new JsonException();
            }

            if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException();
            }

            SubReactorEventInfo baseClass;
            TypeDiscriminator typeDiscriminator = (TypeDiscriminator)reader.GetInt32();
            switch (typeDiscriminator)
            {
                case TypeDiscriminator.ReactorTerminalEvent:
                    if (!reader.Read() || reader.GetString() != "TypeValue")
                    {
                        throw new JsonException();
                    }
                    if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
                    {
                        throw new JsonException();
                    }
                    baseClass = (ReactorTerminalEvent)JsonSerializer.Deserialize(ref reader, typeof(ReactorTerminalEvent), EntryPoint.LocalizedOptions);
                    break;
                case TypeDiscriminator.GeneralReactorEvent:
                    if (!reader.Read() || reader.GetString() != "TypeValue")
                    {
                        throw new JsonException();
                    }
                    if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
                    {
                        throw new JsonException();
                    }
                    baseClass = (GeneralReactorEvent)JsonSerializer.Deserialize(ref reader, typeof(GeneralReactorEvent), EntryPoint.LocalizedOptions);
                    break;
                default:
                    throw new NotSupportedException();
            }

            if (!reader.Read() || reader.TokenType != JsonTokenType.EndObject)
            {
                throw new JsonException();
            }

            return baseClass;
        }

        public override void Write(Utf8JsonWriter writer, SubReactorEventInfo value, JsonSerializerOptions options)
        {
            Logger.Debug("Writing objects");

            writer.WriteStartObject();

            if (value is ReactorTerminalEvent derivedA)
            {
                writer.WriteNumber("TypeDiscriminator", (int)TypeDiscriminator.ReactorTerminalEvent);
                writer.WritePropertyName("TypeValue");
                JsonSerializer.Serialize(writer, derivedA, EntryPoint.LocalizedOptions);
            }
            else if (value is GeneralReactorEvent derivedB)
            {
                writer.WriteNumber("TypeDiscriminator", (int)TypeDiscriminator.GeneralReactorEvent);
                writer.WritePropertyName("TypeValue");
                JsonSerializer.Serialize(writer, derivedB, EntryPoint.LocalizedOptions);
            }
            else
            {
                throw new NotSupportedException();
            }

            writer.WriteEndObject();
        }
    }
}
