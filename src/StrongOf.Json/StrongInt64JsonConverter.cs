// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StrongOf.Json;

/// <summary>
/// System.Text.Json converter for <see cref="StrongInt64{TStrong}"/> values.
/// Uses invariant string representation for numeric wire compatibility.
/// </summary>
/// <typeparam name="TStrong">Concrete strong 64-bit integer type.</typeparam>
public class StrongInt64JsonConverter<TStrong> : JsonConverter<TStrong>
    where TStrong : StrongInt64<TStrong>, IStrongOf<long, TStrong>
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
        // Also accept canonical JSON numbers, which is how OpenAPI describes this type.
        if (reader.TokenType == JsonTokenType.Number)
        {
            return reader.TryGetInt64(out long number) ? TStrong.Create(number) : null;
        }

        // Unescaped single-segment strings are parsed directly from UTF-8 without allocating a string.
        if (reader.TokenType == JsonTokenType.String && !reader.HasValueSequence && !reader.ValueIsEscaped)
        {
            return StrongInt64<TStrong>.TryParse(reader.ValueSpan, CultureInfo.InvariantCulture, out TStrong? parsed) ? parsed : null;
        }

        // Invariant culture keeps parsing independent of the server locale.
        string? value = reader.GetString();
        return string.IsNullOrEmpty(value) is false && StrongInt64<TStrong>.TryParse(value, CultureInfo.InvariantCulture, out TStrong? strong)
            ? strong
            : null;
    }

    /// <summary>
    /// Writes <typeparamref name="TStrong"/> as an invariant-culture JSON string.
    /// </summary>
    /// <param name="writer">The Utf8JsonWriter to write to.</param>
    /// <param name="strong">The value to write.</param>
    /// <param name="options">Options to control the serializer behavior during writing.</param>
    public override void Write(Utf8JsonWriter writer, TStrong strong, JsonSerializerOptions options)
    {
        // Invariant culture avoids locale-specific digits or separators in persisted payloads.
        // Formatting into a stack buffer avoids allocating an intermediate string.
        Span<byte> buffer = stackalloc byte[24];
        if (strong.Value.TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture))
        {
            writer.WriteStringValue(buffer[..written]);
            return;
        }

        writer.WriteStringValue(strong.Value.ToString(CultureInfo.InvariantCulture));
    }
}
