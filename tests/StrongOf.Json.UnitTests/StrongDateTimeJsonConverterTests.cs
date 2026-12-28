// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text;
using System.Text.Json;
using Xunit;

namespace StrongOf.Json.UnitTests;

public class StrongDateTimeJsonConverterTests
{
    private sealed class TestDateTimeOffsetOf(DateTime value) : StrongDateTime<TestDateTimeOffsetOf>(value), IStrongOf<DateTime, TestDateTimeOffsetOf>
    {
        public static TestDateTimeOffsetOf Create(DateTime value) => new(value);
    }

    private readonly StrongDateTimeJsonConverter<TestDateTimeOffsetOf> _converter = new();
    private readonly JsonSerializerOptions _options = new();

    [Fact]
    public void Read_ValidJson_ReturnsStrongDateTime()
    {
        // Arrange
        string json = "{\"Id\": \"2023-12-17T14:24:22.6412808+00:00\"}";

        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes(json));

        // Positioning
        while (reader.Read()) { if (reader.TokenType == JsonTokenType.String) { break; } }

        // Act
        TestDateTimeOffsetOf? result = _converter.Read(ref reader, typeof(TestDateTimeOffsetOf), _options);
        DateTime expected = new DateTime(2023, 12, 17, 14, 24, 22, DateTimeKind.Utc).AddTicks(6412808);

        // Assert: offsets are normalized to UTC, independent of the machine's time zone
        Assert.NotNull(result);
        Assert.Equal(expected, result.Value);
        Assert.Equal(DateTimeKind.Utc, result.Value.Kind);
    }

    [Fact]
    public void Write_ValidStrongDateTime_WritesJson()
    {
        // Arrange
        TestDateTimeOffsetOf strong = TestDateTimeOffsetOf.FromIso8601("2023-12-17T14:24:22.6412808+00:00");
        MemoryStream stream = new();
        using Utf8JsonWriter writer = new(stream);

        // Act
        _converter.Write(writer, strong, _options);
        writer.Flush();
        string json = Encoding.UTF8.GetString(stream.ToArray());

        // Assert
        Assert.Equal("\"2023-12-17T14:24:22.6412808Z\"", json);
    }

    [Fact]
    public void EmptyJsonStringProducesNull()
    {
        _options.Converters.Add(_converter);
        Assert.Null(JsonSerializer.Deserialize<TestDateTimeOffsetOf>("\"\"", _options));
    }

    [Fact]
    public void DictionaryKeyRoundTrips()
    {
        DictionaryKeyTests.RoundTrip(_converter, new TestDateTimeOffsetOf(new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc)));
    }
}
