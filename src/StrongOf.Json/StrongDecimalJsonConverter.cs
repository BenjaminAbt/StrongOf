// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace StrongOf.Json;

/// <summary>
/// System.Text.Json converter for <see cref="StrongDecimal{TStrong}"/> values.
/// Uses invariant string representation for stable wire format across cultures.
/// </summary>
/// <typeparam name="TStrong">Concrete strong decimal type.</typeparam>
public class StrongDecimalJsonConverter<TStrong> : JsonConverter<TStrong>, IStrongOfQuotedNumberConverter
    where TStrong : StrongDecimal<TStrong>, IStrongOf<decimal, TStrong>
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
            return reader.TryGetDecimal(out decimal number) ? TStrong.Create(number) : null;
        }

        return JsonValue.ReadQuotedNumber<TStrong>(ref reader);
    }

    /// <summary>
    /// Writes <typeparamref name="TStrong"/> as an invariant-culture JSON string.
    /// </summary>
    /// <param name="writer">The Utf8JsonWriter to write to.</param>
    /// <param name="strong">The value to write.</param>
    /// <param name="options">Options to control the serializer behavior during writing.</param>
    public override void Write(Utf8JsonWriter writer, TStrong strong, JsonSerializerOptions options)
        => JsonValue.WriteInvariantString(writer, strong.Value);

    /// <inheritdoc />
    public override TStrong ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => JsonValue.RequireKey(Read(ref reader, typeToConvert, options));

    /// <inheritdoc />
    public override void WriteAsPropertyName(Utf8JsonWriter writer, TStrong value, JsonSerializerOptions options)
        => JsonMetadataServices.DecimalConverter.WriteAsPropertyName(writer, value.Value, options);
}
