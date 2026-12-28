// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text;
using System.Text.Json;
using Xunit;

namespace StrongOf.Json.UnitTests;

public class StrongInt64JsonConverterTests
{
    private sealed class TestInt64Of(long value) : StrongInt64<TestInt64Of>(value), IStrongOf<long, TestInt64Of>
    {
        public static TestInt64Of Create(long value) => new(value);
    }

    private readonly StrongInt64JsonConverter<TestInt64Of> _converter = new();
    private readonly JsonSerializerOptions _options = new();

    [Fact]
    public void Read_ValidJson_ReturnsStrongInt64()
    {
        // Arrange
        string json = "{\"Id\": \"123\"}";

        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes(json));

        // Positioning
        while (reader.Read()) { if (reader.TokenType == JsonTokenType.String) { break; } }

        // Act
        TestInt64Of? result = _converter.Read(ref reader, typeof(TestInt64Of), _options);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(123, result.Value);
    }

    [Fact]
    public void Write_ValidStrongInt64_WritesJson()
    {
        // Arrange
        TestInt64Of strong = new(123);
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
        TestInt64Of? value = JsonSerializer.Deserialize<TestInt64Of>("-9223372036854775808", _options);
        Assert.NotNull(value);
        Assert.Equal("\"-9223372036854775808\"", JsonSerializer.Serialize(value, _options));
        Assert.Null(JsonSerializer.Deserialize<TestInt64Of>("9223372036854775808", _options));
        Assert.Null(JsonSerializer.Deserialize<TestInt64Of>("\"\\u0078\"", _options));
        Assert.Equal(42, JsonSerializer.Deserialize<TestInt64Of>("\"\\u00342\"", _options)!.Value);
    }

    [Fact]
    public void EmptyJsonStringProducesNull()
    {
        _options.Converters.Add(_converter);
        Assert.Null(JsonSerializer.Deserialize<TestInt64Of>("\"\"", _options));
    }

    [Fact]
    public void DictionaryKeyRoundTrips()
    {
        DictionaryKeyTests.RoundTrip(_converter, new TestInt64Of(long.MaxValue));
    }
}
