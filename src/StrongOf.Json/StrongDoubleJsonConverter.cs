// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace StrongOf.Json;

/// <summary>
/// System.Text.Json converter for <see cref="StrongDouble{TStrong}"/> values.
/// Serializes to JSON numbers and accepts both numeric and string tokens when reading.
/// </summary>
/// <typeparam name="TStrong">Concrete strong double type.</typeparam>
public class StrongDoubleJsonConverter<TStrong> : JsonConverter<TStrong>
    where TStrong : StrongDouble<TStrong>, IStrongOf<double, TStrong>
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
        if (reader.TokenType == JsonTokenType.Number)
        {
            return TStrong.Create(reader.GetDouble());
        }

        return JsonValue.ReadQuotedNumber<TStrong>(ref reader);
    }

    /// <summary>
    /// Writes <typeparamref name="TStrong"/> as a JSON number token.
    /// </summary>
    /// <param name="writer">The Utf8JsonWriter to write to.</param>
    /// <param name="strong">The value to write.</param>
    /// <param name="options">Options to control the serializer behavior during writing.</param>
    public override void Write(Utf8JsonWriter writer, TStrong strong, JsonSerializerOptions options)
        => writer.WriteNumberValue(strong.Value);

    /// <inheritdoc />
    public override TStrong ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => JsonValue.RequireKey(Read(ref reader, typeToConvert, options));

    /// <inheritdoc />
    public override void WriteAsPropertyName(Utf8JsonWriter writer, TStrong value, JsonSerializerOptions options)
        => JsonMetadataServices.DoubleConverter.WriteAsPropertyName(writer, value.Value, options);
}
