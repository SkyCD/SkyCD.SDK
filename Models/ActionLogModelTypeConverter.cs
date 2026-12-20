using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SkyCD.SDK.Models;

internal sealed class ActionLogModelTypeConverter : JsonConverter<Type>
{
    public override Type Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Type.GetType(reader.GetString() ?? throw new JsonException("Missing action log model type."), throwOnError: true)!;

    public override void Write(Utf8JsonWriter writer, Type value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.AssemblyQualifiedName);
}
