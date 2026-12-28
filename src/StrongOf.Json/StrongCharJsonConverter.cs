// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text.Json;
using System.Text.Json.Serialization;

namespace StrongOf.Json;

/// <summary>
/// System.Text.Json converter for <see cref="StrongChar{TStrong}"/> values.
/// Serializes and deserializes single-character values using string tokens.
/// </summary>
/// <typeparam name="TStrong">Concrete strong character type.</typeparam>
public class StrongCharJsonConverter<TStrong> : JsonConverter<TStrong>
    where TStrong : StrongChar<TStrong>, IStrongOf<char, TStrong>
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
        // A single UTF-16 code unit needs at most six JSON bytes (\uXXXX).
        const int MaxLength = 6;
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType is JsonTokenType.String or JsonTokenType.PropertyName &&
            (reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length) > MaxLength)
        {
            return null;
        }

        Span<char> buffer = stackalloc char[MaxLength];
        return reader.CopyString(buffer) == 1 ? TStrong.Create(buffer[0]) : null;
    }

    /// <summary>
    /// Writes <typeparamref name="TStrong"/> as a JSON string token.
    /// </summary>
    /// <param name="writer">The Utf8JsonWriter to write to.</param>
    /// <param name="strong">The value to write.</param>
    /// <param name="options">Options to control the serializer behavior during writing.</param>
    public override void Write(Utf8JsonWriter writer, TStrong strong, JsonSerializerOptions options)
        => writer.WriteStringValue(stackalloc char[] { strong.Value });

    /// <inheritdoc />
    public override TStrong ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => JsonValue.RequireKey(Read(ref reader, typeToConvert, options));

    /// <inheritdoc />
    public override void WriteAsPropertyName(Utf8JsonWriter writer, TStrong value, JsonSerializerOptions options)
        => writer.WritePropertyName(stackalloc char[] { value.Value });
}
