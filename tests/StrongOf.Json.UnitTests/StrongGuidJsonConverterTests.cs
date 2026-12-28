// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text;
using System.Text.Json;
using Xunit;

namespace StrongOf.Json.UnitTests;

public class StrongGuidJsonConverterTests
{
    private sealed class TestGuidOf(Guid value) : StrongGuid<TestGuidOf>(value), IStrongOf<Guid, TestGuidOf>
    {
        public static TestGuidOf Create(Guid value) => new(value);
    }

    private readonly StrongGuidJsonConverter<TestGuidOf> _converter = new();
    private readonly JsonSerializerOptions _options = new();

    [Fact]
    public void Read_ValidJson_ReturnsStrongGuid()
    {
        // Arrange
        const string json = "{\"Id\": \"d3dd268c-7d12-4e2a-89b9-5368f0b2f38a\"}";

        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes(json));

        // Positioning
        while (reader.Read()) { if (reader.TokenType == JsonTokenType.String) { break; } }

        // Act
        TestGuidOf? result = _converter.Read(ref reader, typeof(TestGuidOf), _options);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("d3dd268c-7d12-4e2a-89b9-5368f0b2f38a", result.Value.ToString());
    }

    [Fact]
    public void Write_ValidStrongGuid_WritesJson()
    {
        // Arrange
        TestGuidOf strong = new(Guid.Parse("d3dd268c-7d12-4e2a-89b9-5368f0b2f38a"));
        MemoryStream stream = new();
        using Utf8JsonWriter writer = new(stream);

        // Act
        _converter.Write(writer, strong, _options);
        writer.Flush();
        string json = Encoding.UTF8.GetString(stream.ToArray());

        // Assert
        Assert.Equal("\"d3dd268c-7d12-4e2a-89b9-5368f0b2f38a\"", json);
    }

    [Fact]
    public void CompactGuidIsAccepted()
    {
        _options.Converters.Add(_converter);
        Guid guid = Guid.NewGuid();
        Assert.Equal(guid, JsonSerializer.Deserialize<TestGuidOf>($"\"{guid:N}\"", _options)?.Value);
    }

    [Fact]
    public void EmptyJsonStringProducesNull()
    {
        _options.Converters.Add(_converter);
        Assert.Null(JsonSerializer.Deserialize<TestGuidOf>("\"\"", _options));
    }

    [Fact]
    public void DictionaryKeyRoundTrips()
    {
        DictionaryKeyTests.RoundTrip(_converter, new TestGuidOf(Guid.NewGuid()));
        _options.Converters.Add(_converter);
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Dictionary<TestGuidOf, int>>("{\"invalid-key\":1}", _options));
    }
}
