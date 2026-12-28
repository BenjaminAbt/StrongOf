// Copyright (c) BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Text.Json.Serialization;
using StrongOf.Domains.Finance;
using StrongOf.Domains.Networking;
using StrongOf.Json;

namespace StrongOf.AspNetCore.IntegrationTests.TestApplication;

[StrongGuid]
public sealed partial class TestUserId { }

[StrongTimeSpan]
public sealed partial class TestDuration { }

[StrongString]
public sealed partial class TestEmailAddress : IValidatable
{
    public bool IsValidFormat() => Value.Contains('@', StringComparison.Ordinal);
}

[StrongInt64]
[JsonConverter(typeof(StrongInt64JsonConverter<TestSequence>))]
public sealed partial class TestSequence;

public sealed record TestResponse(Port Port, Percentage Rate, TestSequence Sequence, TestUserId Id);

public sealed class TestRequest
{
    public TestUserId? Id { get; set; }
    public Port? Port { get; set; }
    public Percentage? Rate { get; set; }
    [JsonPropertyName("contacts")]
    public List<EmailAddress?>? Addresses { get; set; }
    public TestRequest? Child { get; set; }
    public Dictionary<string, Port>? Servers { get; set; }
    public Dictionary<Port, string>? Labels { get; set; }
    [JsonIgnore]
    public Port Ignored => throw new InvalidOperationException("Ignored properties must not be evaluated.");
}
