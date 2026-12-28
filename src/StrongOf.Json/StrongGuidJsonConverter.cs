// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace StrongOf.Json;

/// <summary>
/// System.Text.Json converter for <see cref="StrongGuid{TStrong}"/> values.
/// Uses string wire format compatible with canonical GUID JSON payloads.
/// </summary>
/// <typeparam name="TStrong">Concrete strong GUID type.</typeparam>
public class StrongGuidJsonConverter<TStrong> : JsonConverter<TStrong>
    where TStrong : StrongGuid<TStrong>, IStrongOf<Guid, TStrong>
{
    /// <summary>
    /// Reads JSON and converts it to <typeparamref name="TStrong"/>.
    /// </summary>
    /// <param name="reader">The Utf8JsonReader to read from.</param>
    /// <param name="typeToConvert">The type of object to convert.</param>
    /// <param name="options">Options to control the serializer behavior during reading.</param>
    /// <returns>
    /// Parsed <typeparamref name="TStrong"/> instance, or <see langword="null"/>
    /// when the token is empty or cannot be parsed.
    /// </returns>
    public override TStrong? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Fast path: the canonical "D" format is parsed directly from UTF-8 without allocating a string.
        if (reader.TokenType == JsonTokenType.String && reader.TryGetGuid(out Guid guid))
        {
            return TStrong.Create(guid);
        }

        // Compatibility path for the other formats accepted by Guid.TryParse ("N", "B", "P").
        ReadOnlySpan<char> value = JsonValue.ReadString(in reader, stackalloc char[68]);
        return StrongGuid<TStrong>.TryParse(value, null, out TStrong? strong) ? strong : null;
    }

    /// <summary>
    /// Writes <typeparamref name="TStrong"/> as a JSON string.
    /// </summary>
    /// <param name="writer">The Utf8JsonWriter to write to.</param>
    /// <param name="strong">The value to write.</param>
    /// <param name="options">Options to control the serializer behavior during writing.</param>
    public override void Write(Utf8JsonWriter writer, TStrong strong, JsonSerializerOptions options)
        => writer.WriteStringValue(strong.Value);

    /// <inheritdoc />
    public override TStrong ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => JsonValue.RequireKey(Read(ref reader, typeToConvert, options));

    /// <inheritdoc />
    public override void WriteAsPropertyName(Utf8JsonWriter writer, TStrong value, JsonSerializerOptions options)
        => JsonMetadataServices.GuidConverter.WriteAsPropertyName(writer, value.Value, options);
}
