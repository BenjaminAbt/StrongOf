// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text;
using System.Text.Json;
using Xunit;

namespace StrongOf.Json.UnitTests;

public class StrongTimeSpanJsonConverterTests
{
    private sealed class TestTimeSpanOf(TimeSpan value) : StrongTimeSpan<TestTimeSpanOf>(value), IStrongOf<TimeSpan, TestTimeSpanOf>
    {
        public static TestTimeSpanOf Create(TimeSpan value) => new(value);
    }

    private readonly StrongTimeSpanJsonConverter<TestTimeSpanOf> _converter = new();
    private readonly JsonSerializerOptions _options = new();

    [Fact]
    public void Read_ValidJson_ReturnsStrongTimeSpan()
    {
        // Arrange
        const string json = "{\"Duration\": \"02:03:04\"}";
        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes(json));

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                break;
            }
        }

        // Act
        TestTimeSpanOf? result = _converter.Read(ref reader, typeof(TestTimeSpanOf), _options);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(new TimeSpan(2, 3, 4), result.Value);
    }

    [Fact]
    public void Read_HandlesEscapesAcrossSegments()
    {
        Utf8JsonReader reader = SegmentedJson.CreateReader("\"02\\u00", "3A03:04\"");
        Assert.True(reader.Read());
        Assert.Equal(new TimeSpan(2, 3, 4), _converter.Read(ref reader, typeof(TestTimeSpanOf), _options)?.Value);
    }

    [Fact]
    public void Read_AcceptsLongEscapedInputs()
    {
        _options.Converters.Add(_converter);
        const string Json = "\"\\u0030\\u0032\\u003A\\u0030\\u0033\\u003A\\u0030\\u0034\"";
        Assert.Equal(new TimeSpan(2, 3, 4), JsonSerializer.Deserialize<TestTimeSpanOf>(Json, _options)?.Value);
    }

    [Fact]
    public void Read_NullToken_ReturnsNull()
    {
        Utf8JsonReader reader = new("null"u8);
        Assert.True(reader.Read());
        Assert.Null(_converter.Read(ref reader, typeof(TestTimeSpanOf), _options));
    }

    [Theory]
    [InlineData(long.MinValue)]
    [InlineData(long.MaxValue)]
    [InlineData(-1)]
    public void RoundTrip_PreservesTicks(long ticks)
    {
        _options.Converters.Add(_converter);
        TestTimeSpanOf original = new(TimeSpan.FromTicks(ticks));
        string json = JsonSerializer.Serialize(original, _options);
        Assert.Equal(JsonSerializer.Serialize(original.Value), json);
        Assert.Equal(original, JsonSerializer.Deserialize<TestTimeSpanOf>(json, _options));
    }

    [Fact]
    public void Write_ValidStrongTimeSpan_WritesJson()
    {
        // Arrange
        TestTimeSpanOf strong = new(new TimeSpan(2, 3, 4));
        MemoryStream stream = new();
        using Utf8JsonWriter writer = new(stream);

        // Act
        _converter.Write(writer, strong, _options);
        writer.Flush();
        string json = Encoding.UTF8.GetString(stream.ToArray());
        string? jsonValue = JsonSerializer.Deserialize<string>(json);

        // Assert
        Assert.Equal("02:03:04", jsonValue);
    }

    [Fact]
    public void EmptyJsonStringProducesNull()
    {
        _options.Converters.Add(_converter);
        Assert.Null(JsonSerializer.Deserialize<TestTimeSpanOf>("\"\"", _options));
    }

    [Fact]
    public void DictionaryKeyRoundTrips()
    {
        DictionaryKeyTests.RoundTrip(_converter, new TestTimeSpanOf(TimeSpan.MinValue));
    }
}
