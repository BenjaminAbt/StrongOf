// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text.Json;
using BenchmarkDotNet.Attributes;
using StrongOf.Domains.Finance;
using StrongOf.Domains.Networking;
using StrongOf.Domains.People;
using StrongOf.Domains.Software;
using StrongOf.Json;

namespace StrongOf.Benchmarks.StrongParse;

[MemoryDiagnoser]
public class StrongTextBenchmark
{
    private readonly SemVer _version = new("12.34.56-beta.1+abc");
    private readonly FullName _name = new("John Michael Smith");
    private readonly MacAddress _mac = new("00:1A:2B:3C:4D:5E");
    private readonly MacAddress _compactMac = new("001A2B3C4D5E");
    private readonly IpAddress _ip = new("192.0.2.1");
    private readonly StrongDateTimeJsonConverter<TestStrongDateTime> _dateConverter = new();
    private readonly StrongDateTimeOffsetJsonConverter<TestStrongDateTimeOffset> _offsetConverter = new();
    private readonly StrongDoubleJsonConverter<TestStrongDouble> _doubleConverter = new();
    private readonly StrongCharJsonConverter<Letter> _letterConverter = new();
    private readonly StrongTimeSpanJsonConverter<Duration> _durationConverter = new();

    [Benchmark]
    public bool RejectPort() => Port.TryCreate(70000, out _);

    [Benchmark]
    public bool RejectCurrencyCode() => CurrencyCode.TryCreate("11!", out _);

    [Benchmark]
    public bool RejectEmail() => EmailAddress.TryCreate("bad@", out _);

    [Benchmark]
    public int Major() => _version.TryGetMajor(out int major) ? major : -1;

    [Benchmark]
    public string Initials() => _name.GetInitials();

    [Benchmark]
    public bool ValidateIp() => _ip.IsValidFormat();

    [Benchmark]
    public bool ValidateMac() => _mac.IsValidFormat();

    [Benchmark]
    public string NormalizeMac() => _mac.GetNormalized();

    [Benchmark]
    public bool CompareMac() => _mac == _compactMac;

    [Benchmark]
    public TestStrongDateTime? ReadDate()
    {
        Utf8JsonReader reader = new("\"2024-12-17T14:24:22.6412808Z\""u8);
        reader.Read();
        return _dateConverter.Read(ref reader, typeof(TestStrongDateTime), JsonSerializerOptions.Default);
    }

    [Benchmark]
    public TestStrongDateTimeOffset? ReadOffset()
    {
        Utf8JsonReader reader = new("\"2024-12-17T14:24:22.6412808+02:00\""u8);
        reader.Read();
        return _offsetConverter.Read(ref reader, typeof(TestStrongDateTimeOffset), JsonSerializerOptions.Default);
    }

    [Benchmark]
    public TestStrongDouble? ReadQuotedDouble()
    {
        Utf8JsonReader reader = new("\"12.34\""u8);
        reader.Read();
        return _doubleConverter.Read(ref reader, typeof(TestStrongDouble), JsonSerializerOptions.Default);
    }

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

[StrongDateTimeOffset]
public sealed partial class TestStrongDateTimeOffset;

[StrongDouble]
public sealed partial class TestStrongDouble;
