// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text;
using System.Text.Json;
using Xunit;

namespace StrongOf.Json.UnitTests;

public class StrongDecimalJsonConverterTests
{
    private sealed class TestDecimalOf(decimal value) : StrongDecimal<TestDecimalOf>(value), IStrongOf<decimal, TestDecimalOf>
    {
        public static TestDecimalOf Create(decimal value) => new(value);
    }

    private readonly StrongDecimalJsonConverter<TestDecimalOf> _converter = new();
    private readonly JsonSerializerOptions _options = new();

    [Fact]
    public void Read_ValidJson_ReturnsStrongDecimal()
    {
        // Arrange
        string json = "{\"Id\": \"123\"}";

        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes(json));

        // Positioning
        while (reader.Read()) { if (reader.TokenType == JsonTokenType.String) { break; } }

        // Act
        TestDecimalOf? result = _converter.Read(ref reader, typeof(TestDecimalOf), _options);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(123m, result.Value);
    }

    [Fact]
    public void Write_ValidStrongDecimal_WritesJson()
    {
        // Arrange
        TestDecimalOf strong = new(123m);
        MemoryStream stream = new();
        using Utf8JsonWriter writer = new(stream);

        // Act
        _converter.Write(writer, strong, _options);
        writer.Flush();
        string json = Encoding.UTF8.GetString(stream.ToArray());

        // Assert
        Assert.Equal("\"123\"", json);
    }

    [Fact]
    public void NumericTokenPreservesPrecisionAndWritesInvariantString()
    {
        _options.Converters.Add(_converter);
        TestDecimalOf? value = JsonSerializer.Deserialize<TestDecimalOf>("-0.1234567890123456789012345678", _options);
        Assert.NotNull(value);
        Assert.Equal("\"-0.1234567890123456789012345678\"", JsonSerializer.Serialize(value, _options));
        Assert.Null(JsonSerializer.Deserialize<TestDecimalOf>("1e100", _options));
        Assert.Null(JsonSerializer.Deserialize<TestDecimalOf>("\"\\u0078\"", _options));
        Assert.Equal(42, JsonSerializer.Deserialize<TestDecimalOf>("\"\\u00342\"", _options)!.Value);
    }

    [Fact]
    public void EmptyJsonStringProducesNull()
    {
        _options.Converters.Add(_converter);
        Assert.Null(JsonSerializer.Deserialize<TestDecimalOf>("\"\"", _options));
    }

    [Fact]
    public void DictionaryKeyRoundTrips()
    {
        DictionaryKeyTests.RoundTrip(_converter, new TestDecimalOf(decimal.MaxValue));
    }

    [Theory]
    [InlineData("\"1,5\"")]
    [InlineData("\"1\\u002C5\"")]
    [InlineData("\"1,234.56\"")]
    public void RejectsAmbiguousNumbers(string input)
    {
        _options.Converters.Add(_converter);
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<TestDecimalOf>(input, _options));
    }
}
