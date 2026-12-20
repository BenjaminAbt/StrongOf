// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Diagnostics;
using System.Globalization;
using System.Text.Json;

namespace StrongOf.Json;

internal static class JsonValue
{
    // CopyString decodes escapes and handles tokens spanning multiple input buffers.
    // Preserve support for longer legacy inputs without sizing stack allocations from input.
    public static ReadOnlySpan<char> ReadString(ref readonly Utf8JsonReader reader, Span<char> buffer)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return default;
        }

        long length = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
        return length <= buffer.Length ? buffer[..reader.CopyString(buffer)] : reader.GetString().AsSpan();
    }

    public static TStrong? ReadQuotedNumber<TStrong>(ref Utf8JsonReader reader)
        where TStrong : class, IUtf8SpanParsable<TStrong>, ISpanParsable<TStrong>
    {
        if (reader.TokenType == JsonTokenType.String && !reader.HasValueSequence && !reader.ValueIsEscaped)
        {
            return TStrong.TryParse(reader.ValueSpan, CultureInfo.InvariantCulture, out TStrong? parsed) ? parsed : null;
        }

        ReadOnlySpan<char> text = ReadString(in reader, stackalloc char[64]);
        return TStrong.TryParse(text, CultureInfo.InvariantCulture, out TStrong? value) ? value : null;
    }

    // Invariant Int32, Int64 and Decimal need at most 31 bytes. Round-trip dates need at most 33.
    public static void WriteInvariantString<T>(Utf8JsonWriter writer, T value, ReadOnlySpan<char> format = default)
        where T : struct, IUtf8SpanFormattable
    {
        Span<byte> buffer = stackalloc byte[64];
        bool success = value.TryFormat(buffer, out int written, format, CultureInfo.InvariantCulture);
        Debug.Assert(success);
        writer.WriteStringValue(buffer[..written]);
    }
}
