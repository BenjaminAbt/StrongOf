// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace StrongOf.Json.UnitTests;

internal static class DictionaryKeyTests
{
    internal static void RoundTrip<T>(JsonConverter<T> converter, T key) where T : class
    {
        JsonSerializerOptions options = new() { Converters = { converter } };
        Dictionary<T, int> original = new() { [key] = 123 };
        string json = JsonSerializer.Serialize(original, options);
        Dictionary<T, int>? restored = JsonSerializer.Deserialize<Dictionary<T, int>>(json, options);
        Assert.NotNull(restored);
        Assert.Equal(123, restored[key]);
    }
}
