// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text.Json;
using BenchmarkDotNet.Attributes;
using StrongOf.Domains.People;
using StrongOf.Domains.Software;
using StrongOf.Json;

namespace StrongOf.Benchmarks.StrongParse;

[MemoryDiagnoser]
public class StrongTextBenchmark
{
    private readonly SemVer _version = new("12.34.56-beta.1+abc");
    private readonly FullName _name = new("John Michael Smith");
    private readonly StrongCharJsonConverter<Letter> _letterConverter = new();
    private readonly StrongTimeSpanJsonConverter<Duration> _durationConverter = new();

    [Benchmark]
    public int Major() => _version.TryGetMajor(out int major) ? major : -1;

    [Benchmark]
    public string Initials() => _name.GetInitials();

    [Benchmark]
    public Letter? ReadLetter()
    {
        Utf8JsonReader reader = new("\"a\""u8);
        reader.Read();
        return _letterConverter.Read(ref reader, typeof(Letter), JsonSerializerOptions.Default);
    }

    [Benchmark]
    public Duration? ReadDuration()
    {
        Utf8JsonReader reader = new("\"02:03:04\""u8);
        reader.Read();
        return _durationConverter.Read(ref reader, typeof(Duration), JsonSerializerOptions.Default);
    }
}

[StrongChar]
public sealed partial class Letter;

[StrongTimeSpan]
public sealed partial class Duration;
