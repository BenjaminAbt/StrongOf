// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text;
using System.Text.Json;
using Xunit;

namespace StrongOf.Json.UnitTests;

public class StrongCharJsonConverterTests
{
    private sealed class TestCharOf(char value) : StrongChar<TestCharOf>(value), IStrongOf<char, TestCharOf>
    {
        public static TestCharOf Create(char value) => new(value);
    }

    private readonly StrongCharJsonConverter<TestCharOf> _converter = new();
    private readonly JsonSerializerOptions _options = new();

    [Fact]
    public void Read_ValidJson_ReturnsStrongChar()
    {
        // Arrange
        string json = "{\"Id\": \"a\"}";

        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes(json));

        // Positioning
        while (reader.Read()) { if (reader.TokenType == JsonTokenType.String) { break; } }

        // Act
        TestCharOf? result = _converter.Read(ref reader, typeof(TestCharOf), _options);

        // Assert
        Assert.NotNull(result);
        Assert.Equal('a', result.Value);
    }

    [Fact]
    public void Read_HandlesEscapesAcrossSegments()
    {
        Utf8JsonReader reader = SegmentedJson.CreateReader("\"\\u00", "E9\"");
        Assert.True(reader.Read());
        Assert.Equal('é', _converter.Read(ref reader, typeof(TestCharOf), _options)?.Value);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("\"ab\"")]
    [InlineData("\"abcdefg\"")]
    [InlineData("\"😀\"")]
    public void Read_WithoutExactlyOneChar_ReturnsNull(string json)
    {
        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes(json));
        Assert.True(reader.Read());
        Assert.Null(_converter.Read(ref reader, typeof(TestCharOf), _options));
    }

    [Fact]
    public void Read_NumberIsNotAString()
    {
        _options.Converters.Add(_converter);
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<TestCharOf>("1234567", _options));
    }

    [Fact]
    public void Write_ValidStrongChar_WritesJson()
    {
        // Arrange
        TestCharOf strong = new('a');
        MemoryStream stream = new();
        using Utf8JsonWriter writer = new(stream);

        // Act
        _converter.Write(writer, strong, _options);
        writer.Flush();
        string json = Encoding.UTF8.GetString(stream.ToArray());

        // Assert
        Assert.Equal("\"a\"", json);
    }

    [Fact]
    public void EmptyJsonStringProducesNull()
    {
        _options.Converters.Add(_converter);
        Assert.Null(JsonSerializer.Deserialize<TestCharOf>("\"\"", _options));
    }

    [Fact]
    public void DictionaryKeyRoundTrips()
    {
        DictionaryKeyTests.RoundTrip(_converter, new TestCharOf('\u00e9'));
        _options.Converters.Add(_converter);
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Dictionary<TestCharOf, int>>("{\"invalid-key\":1}", _options));
    }
}
