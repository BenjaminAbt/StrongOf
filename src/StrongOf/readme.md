# StrongOf

StrongOf helps to implement primitives as a strong type that represents a domain object (e.g. `UserId`, `EmailAddress`, etc.). It is a simple class that wraps a value and provides a few helper methods, preventing parameter-order bugs at compile time.

## NativeAOT

The core package supports NativeAOT and trimming on .NET 9 through .NET 11. Both hand-written
`IStrongOf<TValue, TSelf>.Create` implementations and source-generated factories use static dispatch.
The source generator executes at build time and is not a runtime dependency.

```csharp
using StrongOf.SourceGeneration;

[StrongGuid]
public sealed partial class UserId;
```

Source-generated classes must be top-level, non-generic and partial. `UserId<T>` is rejected with
`STRONG005`; the generic marker syntax `[Strong<Guid>]` remains supported.

Set `<PublishAot>true</PublishAot>` in the consuming application and publish for a specific RID.
The core library sets `IsAotCompatible=true`; its .NET 10+ builds additionally verify referenced AOT
metadata with `VerifyReferenceAotCompatibility=true`. This opt-in check is separate from the code analyzers.

The [native example](https://github.com/BenjaminAbt/StrongOf/tree/main/samples/StrongOf.NativeAot)
is published and executed in CI for .NET 9/10/11 on Windows x64 and Linux x64. Framework integration
packages do not inherit the core package's compatibility guarantee. For JSON, use the
[generated-context example](https://github.com/BenjaminAbt/StrongOf/blob/main/src/StrongOf.Json/readme.md).

## Available Base Types

| Base Class | Wraps |
|------------|-------|
| `StrongString<T>` | `string` |
| `StrongGuid<T>` | `Guid` |
| `StrongInt32<T>` | `int` |
| `StrongInt64<T>` | `long` |
| `StrongDecimal<T>` | `decimal` |
| `StrongDouble<T>` | `double` |
| `StrongChar<T>` | `char` |
| `StrongBoolean<T>` | `bool` |
| `StrongDateTime<T>` | `DateTime` |
| `StrongDateTimeOffset<T>` | `DateTimeOffset` |
| `StrongTimeSpan<T>` | `TimeSpan` |

## Quick Start

```csharp
using StrongOf.SourceGeneration;

UserId userId = new(Guid.NewGuid());
Guid rawId = userId.Value;
Guid? nullableGuid = null;
UserId? optional = UserId.FromGuid(nullableGuid); // null

Guid[] values = [rawId, Guid.NewGuid()];
List<UserId> ids = UserId.From(values);
ids.Sort();

if (UserId.TryParse(rawId.ToString(), out UserId? parsed))
{
    Console.WriteLine(parsed == userId); // True
}

[StrongGuid]
public sealed partial class UserId;
```

## Comparisons and number parsing

The bundled analyzer reports `STRONG007` when a comparison between different strong types
would silently use an `object` overload. Compare matching strong types or explicitly select
the primitive values when that comparison is intentional.

Default `StrongDecimal` and `StrongDouble` parsing honors the provider's decimal separator and
rejects digit grouping. For example, `1,5` parses as 1.5 with `de-DE` and fails with the invariant
culture. Use the `StrongDecimal.TryParse` overload with explicit `NumberStyles` when grouping is required.

## Generic TypeConverters

Use `[TypeConverter]` to associate a converter with a strong type.

```csharp
using System.ComponentModel;
using StrongOf;
using StrongOf.SourceGeneration;

[StrongGuid]
[TypeConverter(typeof(StrongGuidTypeConverter<UserId>))]
public sealed partial class UserId;
```

Converters are available for `string`, `Guid`, `int`, `long`, `decimal`, `double`, `bool`, `DateTime` and `TimeSpan`.

The converters themselves can be instantiated directly in native applications. Reflection-based discovery
through `TypeDescriptor` has its own trimming requirements; a converter attribute does not make an arbitrary
consumer framework NativeAOT-compatible.

## ISO 8601 parsing

`FromIso8601` and `TryParseIso8601` handle time zones according to the wrapped type.

- `StrongDateTime` converts timestamps with `Z` or an explicit offset to UTC. Without a zone, the result has `DateTimeKind.Unspecified`.
- `StrongDateTimeOffset` requires seconds, zero to seven fractional digits and either `Z` or an explicit offset. It preserves the offset. Call `Value.ToUniversalTime()` for UTC.

## Interfaces

- `IStrongOf` - base marker interface
- `IStrongString`, `IStrongGuid`, `IStrongInt32`, etc. - for generic constraints
- `IValidatable` - for types that validate their own format via `IsValidFormat()`

## GitHub

See https://github.com/BenjaminAbt/StrongOf
