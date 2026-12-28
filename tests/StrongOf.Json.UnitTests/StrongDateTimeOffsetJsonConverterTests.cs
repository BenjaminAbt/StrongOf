// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Globalization;
using System.Text;
using System.Text.Json;
using Xunit;

namespace StrongOf.Json.UnitTests;

public class StrongDateTimeOffsetJsonConverterTests
{
    private sealed class TestDateTimeOffsetOf(DateTimeOffset value) : StrongDateTimeOffset<TestDateTimeOffsetOf>(value), IStrongOf<DateTimeOffset, TestDateTimeOffsetOf>
    {
        public static TestDateTimeOffsetOf Create(DateTimeOffset value) => new(value);
    }

    private readonly StrongDateTimeOffsetJsonConverter<TestDateTimeOffsetOf> _converter = new();
    private readonly JsonSerializerOptions _options = new();

    [Theory]
    [InlineData("2026-10-04T12:34:56+02:00")]
    [InlineData("2026-10-04T12:34:56.123-05:30")]
    [InlineData("2026-10-04T12:34:56Z")]
    public void Read_Iso8601_PreservesOffset(string input)
    {
        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes('"' + input + '"'));
        Assert.True(reader.Read());

        TestDateTimeOffsetOf? result = _converter.Read(ref reader, typeof(TestDateTimeOffsetOf), _options);

        Assert.NotNull(result);
        Assert.True(DateTimeOffset.Parse(input, CultureInfo.InvariantCulture).EqualsExact(result.Value));
    }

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
        DateTimeOffset expected = DateTimeOffset.ParseExact("2023-12-17T14:24:22.6412808+00:00", "o",
            CultureInfo.InvariantCulture.DateTimeFormat, DateTimeStyles.AdjustToUniversal);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result.Value);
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
        string? jsonValue = JsonSerializer.Deserialize<string>(json);

        // Assert
        Assert.Equal("2023-12-17T14:24:22.6412808+00:00", jsonValue);
    }

    [Fact]
    public void EscapedOffsetAcrossSegmentsRetainsTicksAndOffset()
    {
        Utf8JsonReader reader = SegmentedJson.CreateReader("\"2025-01-02T03:04:05.0000001\\u00", "2B05:30\"");
        Assert.True(reader.Read());
        TestDateTimeOffsetOf? value = _converter.Read(ref reader, typeof(TestDateTimeOffsetOf), _options);
        Assert.NotNull(value);
        Assert.Equal(TimeSpan.FromMinutes(330), value.Value.Offset);
        Assert.Equal(1, value.Value.Ticks % TimeSpan.TicksPerSecond);
        _options.Converters.Add(_converter);
        string json = JsonSerializer.Serialize(value, _options);
        Assert.Equal("2025-01-02T03:04:05.0000001+05:30", JsonSerializer.Deserialize<string>(json));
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
        DictionaryKeyTests.RoundTrip(_converter, new TestDateTimeOffsetOf(new DateTimeOffset(2026, 6, 1, 12, 30, 0, TimeSpan.FromHours(2))));
    }
}
