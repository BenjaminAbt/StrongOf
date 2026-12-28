<div align="center">

<img src="res/strongof.png" alt="StrongOf rhinoceros with a golden cube" width="180" />

# StrongOf

**Strongly typed primitives for .NET**

Give identifiers, quantities and other domain values their own C# types. StrongOf includes a source generator, ready-to-use domain types and integrations for JSON, ASP.NET Core, Entity Framework Core and FluentValidation.

[![Build](https://img.shields.io/github/actions/workflow/status/BenjaminAbt/StrongOf/main-build.yml?branch=main&logo=githubactions&label=build)](https://github.com/BenjaminAbt/StrongOf/actions/workflows/main-build.yml)
[![Coverage: 100% line and branch coverage, enforced in CI](https://img.shields.io/badge/coverage-100%25-brightgreen)](#build-and-test)
[![NuGet](https://img.shields.io/nuget/v/StrongOf?logo=nuget)](https://nubrowse.com/packages/StrongOf)
[![Downloads](https://img.shields.io/nuget/dt/StrongOf?label=downloads)](https://nubrowse.com/packages/StrongOf)
[![MIT license](https://img.shields.io/github/license/BenjaminAbt/StrongOf)](LICENSE)

[![.NET 9, 10 and 11](https://img.shields.io/badge/.NET-9%20%7C%2010%20%7C%2011-512BD4?logo=dotnet)](#build-and-test)
[![Native AOT and trimming](https://img.shields.io/badge/core-Native%20AOT%20%26%20trimming-512BD4)](#native-aot-and-trimming)
[![Strong-named assemblies](https://img.shields.io/badge/strong--named-yes-blue)](#build-and-test)
[![SourceLink enabled](https://img.shields.io/badge/SourceLink-enabled-blue)](https://learn.microsoft.com/dotnet/standard/library-guidance/sourcelink)

[![GitHub stars](https://img.shields.io/github/stars/BenjaminAbt/StrongOf?logo=github)](https://github.com/BenjaminAbt/StrongOf/stargazers)
[![Last commit](https://img.shields.io/github/last-commit/BenjaminAbt/StrongOf/main?logo=github)](https://github.com/BenjaminAbt/StrongOf/commits/main)
[![Open issues](https://img.shields.io/github/issues/BenjaminAbt/StrongOf?logo=github)](https://github.com/BenjaminAbt/StrongOf/issues)

</div>

## NuGet

| Package | Version | Downloads | Install |
| --- | --- | --- | --- |
| **[StrongOf](https://nubrowse.com/packages/StrongOf)**<br><sub>Primitive wrappers and the bundled source generator</sub> | [![Version](https://img.shields.io/nuget/v/StrongOf?logo=nuget)](https://nubrowse.com/packages/StrongOf) | [![Downloads](https://img.shields.io/nuget/dt/StrongOf?label=downloads)](https://nubrowse.com/packages/StrongOf) | `dotnet add package StrongOf` |
| **[StrongOf.Domains](https://nubrowse.com/packages/StrongOf.Domains)**<br><sub>Ready-to-use domain types</sub> | [![Version](https://img.shields.io/nuget/v/StrongOf.Domains?logo=nuget)](https://nubrowse.com/packages/StrongOf.Domains) | [![Downloads](https://img.shields.io/nuget/dt/StrongOf.Domains?label=downloads)](https://nubrowse.com/packages/StrongOf.Domains) | `dotnet add package StrongOf.Domains` |
| **[StrongOf.Json](https://nubrowse.com/packages/StrongOf.Json)**<br><sub>System.Text.Json converters</sub> | [![Version](https://img.shields.io/nuget/v/StrongOf.Json?logo=nuget)](https://nubrowse.com/packages/StrongOf.Json) | [![Downloads](https://img.shields.io/nuget/dt/StrongOf.Json?label=downloads)](https://nubrowse.com/packages/StrongOf.Json) | `dotnet add package StrongOf.Json` |
| **[StrongOf.AspNetCore](https://nubrowse.com/packages/StrongOf.AspNetCore)**<br><sub>Model binding, validation filters and OpenAPI</sub> | [![Version](https://img.shields.io/nuget/v/StrongOf.AspNetCore?logo=nuget)](https://nubrowse.com/packages/StrongOf.AspNetCore) | [![Downloads](https://img.shields.io/nuget/dt/StrongOf.AspNetCore?label=downloads)](https://nubrowse.com/packages/StrongOf.AspNetCore) | `dotnet add package StrongOf.AspNetCore` |
| **[StrongOf.EntityFrameworkCore](https://nubrowse.com/packages/StrongOf.EntityFrameworkCore)**<br><sub>EF Core value converters and conventions</sub> | [![Version](https://img.shields.io/nuget/v/StrongOf.EntityFrameworkCore?logo=nuget)](https://nubrowse.com/packages/StrongOf.EntityFrameworkCore) | [![Downloads](https://img.shields.io/nuget/dt/StrongOf.EntityFrameworkCore?label=downloads)](https://nubrowse.com/packages/StrongOf.EntityFrameworkCore) | `dotnet add package StrongOf.EntityFrameworkCore` |
| **[StrongOf.FluentValidation](https://nubrowse.com/packages/StrongOf.FluentValidation)**<br><sub>FluentValidation rules for strong types</sub> | [![Version](https://img.shields.io/nuget/v/StrongOf.FluentValidation?logo=nuget)](https://nubrowse.com/packages/StrongOf.FluentValidation) | [![Downloads](https://img.shields.io/nuget/dt/StrongOf.FluentValidation?label=downloads)](https://nubrowse.com/packages/StrongOf.FluentValidation) | `dotnet add package StrongOf.FluentValidation` |

The runtime packages target .NET 9, 10 and 11. The core package includes the `netstandard2.0` source generator.

## Why StrongOf?

A method accepting two `Guid` arguments allows callers to swap a tenant ID and a user ID. Give each identifier a type and the compiler checks every call.

```csharp
using StrongOf.SourceGeneration;

[StrongGuid]
public partial class TenantId;

[StrongGuid]
public partial class UserId;

public interface IUserStore
{
    Task<bool> ExistsAsync(TenantId tenantId, UserId userId);
}
```

## Usage

The recommended approach is to define strong types with the built-in source generator. If you prefer the classic hand-written form, that is still fully supported and shown afterwards.

### Generated types

```csharp
using StrongOf.SourceGeneration;

[Strong<Guid>]
public partial class OrderId;

public static class Orders
{
    public static OrderId NewId() => OrderId.From(Guid.NewGuid());
}
```

The [source generator](#source-generator) supplies the constructor, base class and factory.

### Usage without source generators

The classic hand-written form keeps the implementation explicit. All strong types inherit from `StrongOf<TTarget, TStrong>`, and hand-written types must implement `IStrongOf<TTarget, TStrong>` so generic `From(...)` calls can dispatch through a trim-safe static `Create` method.

```csharp
using StrongOf;

public sealed class UserId(Guid value) : StrongGuid<UserId>(value), IStrongOf<Guid, UserId>
{
    public static UserId Create(Guid value) => new(value);
}
```

Use `new` when you know the concrete type. In generic code, `From` calls the static `Create` implementation.

```csharp
UserId userId1 = new(Guid.NewGuid());
UserId userId2 = UserId.From(Guid.NewGuid());
```

## API Reference

### Bulk conversion helpers

Choose the conversion helper by the input and the collection you need.

```csharp
Guid[] ids = [Guid.NewGuid(), Guid.NewGuid()];

List<UserId> list = UserId.From(ids);
UserId[] array = UserId.FromArray(ids);
UserId[] first = UserId.FromSpan(ids.AsSpan(0, 1));
```

`From(IEnumerable<T>)` preallocates the list when it can determine the count without enumerating the source.
`FromArray` and `FromSpan` fill the result array directly. Each element still gets its own wrapper.
Passing a null collection to `From` or `FromArray` returns null.

### Validation helpers for custom domain types

`new` and `From` wrap the supplied value without checking domain rules. Use `TryCreate` at input
boundaries. The `[NotNullWhen(true)]` annotation lets callers use the result immediately on success.

#### With the source generator

```csharp
using System.Diagnostics.CodeAnalysis;
using StrongOf;
using StrongOf.SourceGeneration;

[StrongString]
public partial class Email
{
    public static bool TryCreate(string? value, [NotNullWhen(true)] out Email? result)
        => StrongValidation.TryCreate(value, IsValid, Email.Create, out result);

    private static bool IsValid(string value) => value.Contains('@');
}
```

#### Without the source generator

```csharp
using System.Diagnostics.CodeAnalysis;
using StrongOf;

public sealed class Email(string value) : StrongString<Email>(value), IStrongOf<string, Email>
{
    public static Email Create(string value) => new(value);

    public static bool TryCreate(string? value, [NotNullWhen(true)] out Email? result)
        => StrongValidation.TryCreate(value, IsValid, Create, out result);

    private static bool IsValid(string value) => value.Contains('@');
}
```

The `@` check illustrates the factory pattern. For a built-in email type, see `EmailAddress` in `StrongOf.Domains.Networking`.

## StrongOf.Domains

`StrongOf.Domains` ships a collection of ready-to-use strong types organized into namespaces by domain area:

| Namespace | Types |
|-----------|-------|
| `StrongOf.Domains.Identity` | `CorrelationId`, `EntityId`, `TenantId`, `Token`, `Username` |
| `StrongOf.Domains.People` | `Age`, `BirthYear`, `DateOfBirth`, `FirstName`, `FullName`, `LastName`, `MiddleName`, `PhoneNumber` |
| `StrongOf.Domains.Postal` | `City`, `CountryCode`, `CountryName`, `HouseNumber`, `Street`, `ZipCode` |
| `StrongOf.Domains.Geography` | `GeoCoordinate`, `Latitude`, `Longitude` |
| `StrongOf.Domains.Networking` | `EmailAddress`, `HostName`, `HttpMethod`, `IpAddress`, `MacAddress`, `Port`, `Url` |
| `StrongOf.Domains.Finance` | `CurrencyCode`, `Iban`, `Percentage` |
| `StrongOf.Domains.Commerce` | `Priority`, `Quantity`, `Sku` |
| `StrongOf.Domains.Localization` | `LanguageCode`, `Locale`, `TimeZoneId` |
| `StrongOf.Domains.Measurement` | `HeightCm`, `TemperatureCelsius`, `WeightKg` |
| `StrongOf.Domains.Media` | `ColorHex`, `FileExtension`, `FilePath`, `Isbn`, `MimeType`, `Slug` |
| `StrongOf.Domains.Software` | `SemVer` |

### Validation, equality and ordering

Use `TryCreate` to validate input before construction or `IsValidFormat()` to check an existing value.
For IBANs, `TryCreate` checks the structure. Call `IsValidChecksum()` separately to verify the check digits.

```csharp
using StrongOf.Domains.Finance;
using StrongOf.Domains.Networking;

CurrencyCode upper = new("EUR");
CurrencyCode lower = new("eur");
HashSet<CurrencyCode> distinct = [upper, lower];
SortedSet<CurrencyCode> sorted = [upper, lower];
Console.WriteLine((distinct.Count, sorted.Count)); // (1, 1)
Console.WriteLine(lower.Value);                    // eur

Console.WriteLine(IpAddress.TryCreate("127.1", out _)); // False
MacAddress mac = new("001a2b3c4d5e");
Console.WriteLine(mac.GetNormalized());                 // 00:1A:2B:3C:4D:5E
```

`CurrencyCode` and other [case-insensitive domain types](src/StrongOf.Domains/readme.md#key-features)
use the same comparison rules for equality, hashing and sorting. `Value` keeps the original spelling.
Valid MAC addresses also compare equally across compact, colon-separated and hyphen-separated forms.
IPv4 input requires four decimal octets.

`SemVer` sorts numeric components by magnitude and prereleases before releases.
Use `ComparePrecedenceTo` to ignore build metadata. Default ordering breaks ties by exact spelling
so distinct builds remain separate keys in sorted collections. Unchecked invalid versions sort
before valid ones in ordinal order.

### Global usings

Add the namespaces you use frequently to `GlobalUsings.cs`. The following imports cover the `User` example.

```csharp
// GlobalUsings.cs
global using StrongOf.Domains.Identity;
global using StrongOf.Domains.People;
global using StrongOf.Domains.Postal;
global using StrongOf.Domains.Networking;
```

```csharp
public class User
{
    public required TenantId TenantId { get; init; }
    public required EntityId Id { get; init; }
    public required FirstName FirstName { get; init; }
    public required LastName LastName { get; init; }
    public required EmailAddress Email { get; init; }
    public required CountryCode Country { get; init; }
}
```

If you also import `System.Net.Http`, qualify `StrongOf.Domains.Networking.HttpMethod` to avoid an ambiguous type name.

## Source Generator

Upgrading from v2? See the [migration guide](#migrations).

Apply one marker to a top-level, non-generic `partial class`. The forms `[StrongGuid]`,
`[Strong<Guid>]` and `[Strong(typeof(Guid))]` all generate a GUID wrapper.

```csharp
using StrongOf.SourceGeneration;

[Strong<Guid>]
public partial class UserId;

[StrongGuid]
public partial class TenantId;

[StrongString]
public partial class Email;

[Strong<string>]
public partial class Alias;

[StrongInt32]
public partial class Quantity;

[StrongDecimal]
public partial class Amount;
```

The generator supplies the constructor, base class and static `Create` factory at compile time.
You can add methods directly to the marked class.

```csharp
using StrongOf.SourceGeneration;

[StrongString]
public partial class Email
{
    public bool LooksLikeEmail() => Value.Contains('@');
}
```

### Generator diagnostics

| Diagnostic | How to fix it |
| --- | --- |
| `STRONG001` | Add `partial` to the class declaration. |
| `STRONG002` | Move the class out of its enclosing type. |
| `STRONG003` | Choose a supported primitive from the table below. |
| `STRONG004` | Keep exactly one marker on the class. |
| `STRONG005` | Remove type parameters from the class. The marker itself can be generic. |
| `STRONG006` | Use a concrete, non-static class. Records and file-local classes are unsupported. |
| `STRONG007` | Compare values of the same strong type. The bundled analyzer rejects accidental comparisons such as `tenantId == userId`. |

### Available marker attributes

The following marker attributes are available in `StrongOf.SourceGeneration`:

| Attribute | Wraps |
|-----------|-------|
| `[Strong<TTarget>]` | Generic form (same supported primitive set as below) |
| `[Strong(typeof(TTarget))]` | Type argument supplied via `typeof` |
| `[StrongBoolean]` | `bool` |
| `[StrongChar]` | `char` |
| `[StrongDateTime]` | `DateTime` |
| `[StrongDateTimeOffset]` | `DateTimeOffset` |
| `[StrongDecimal]` | `decimal` |
| `[StrongDouble]` | `double` |
| `[StrongGuid]` | `Guid` |
| `[StrongInt32]` | `int` |
| `[StrongInt64]` | `long` |
| `[StrongString]` | `string` |
| `[StrongTimeSpan]` | `TimeSpan` |

## Real-World Examples

### Usage with JSON

Use [StrongOf.Json](https://NuBrowse.com/packages/StrongOf.Json) with generated JSON metadata.
For strong types generated in the same project, place the converter attribute on the strong type itself:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using StrongOf.Json;
using StrongOf.SourceGeneration;

UserDto user = new() { Id = UserId.From(Guid.NewGuid()) };
string json = JsonSerializer.Serialize(user, AppJsonContext.Default.UserDto);
UserDto restored = JsonSerializer.Deserialize(json, AppJsonContext.Default.UserDto)!;

[StrongGuid]
[JsonConverter(typeof(StrongGuidJsonConverter<UserId>))]
public sealed partial class UserId;

public sealed class UserDto
{
    public UserId Id { get; set; } = null!;
}

[JsonSerializable(typeof(UserDto))]
internal partial class AppJsonContext : JsonSerializerContext;
```

The two source generators do not see each other's generated implementations. For a freshly generated
strong type, using only a property-level converter can produce `CS7036` in the JSON-generated code.
The explicit type-level attribute above avoids that problem. A converter alone also does not replace
the JSON context needed by NativeAOT. See [JSON documentation](src/StrongOf.Json/readme.md) for options,
precompiled domain types and wire formats.

`FromIso8601`, `TryParseIso8601` and the JSON converters use the same timestamp rules.

| Input | `StrongDateTime` | `StrongDateTimeOffset` |
| --- | --- | --- |
| `2026-01-15T10:30:00+02:00` | `08:30` UTC | `10:30` with offset `+02:00` |
| `2026-01-15T10:30:00Z` | `10:30` UTC | `10:30` with offset `+00:00` |
| `2026-01-15T10:30:00` | `10:30` with `DateTimeKind.Unspecified` | Rejected |

All eleven converters support strong types as JSON dictionary keys. Invalid keys throw `JsonException`.
Use a decimal point without grouping separators in numeric strings. Quoted values like `"1,5"` throw
`JsonException` to prevent accidental magnitude changes.

Both timestamp converters write the round-trip `O` format. Use `Value.ToUniversalTime()` to convert a preserved offset to UTC.

### Usage with ASP.NET Core

This extension does not make ASP.NET Core MVC NativeAOT-compatible. Assembly-scanning registration is
annotated with `RequiresUnreferencedCode`, and automatic generic binder registration with
`RequiresDynamicCode`. See the [adapter documentation](src/StrongOf.AspNetCore/readme.md) for the boundary.

Register the MVC binders for your strong types with [StrongOf.AspNetCore](https://NuBrowse.com/packages/StrongOf.AspNetCore).

```csharp
using StrongOf.AspNetCore.Mvc;
using StrongOf.Domains.Networking;

builder.Services.AddControllers(options =>
    options.AddStrongOfModelBinderProvider(
        typeof(UserId),
        typeof(EmailAddress)));
```

If your strong types live in one or more assemblies, you can also register them by assembly scan:

```csharp
using StrongOf.AspNetCore.Mvc;

builder.Services.AddControllers(options =>
    options.AddStrongOfModelBinderProviderFromAssemblies(typeof(UserId).Assembly));
```

The binder treats missing or blank input as absent. When a nonblank value fails to parse, the
binder adds an error to `ModelState` under the field name.
See [custom binders](src/StrongOf.AspNetCore/readme.md#custom-binders) to restrict accepted formats.

#### Usage with Minimal APIs

Minimal APIs bind strong types from route and query parameters through `IParsable<TSelf>`.
Add the validation filter to enforce domain rules after binding.

```csharp
using StrongOf.AspNetCore.MinimalApis;
using StrongOf.Domains.Networking;

app.MapGet("/users/{id}", (UserId id) => Results.Ok(id.Value));
app.MapGet("/users", (EmailAddress email) => Results.Text(email.Value))
   .WithStrongOfValidation();
```

`WithStrongOfValidation()` inspects the handler signature and JSON body contract at startup.
It checks `IValidatable` parameters and nested values in request DTOs, arrays, lists and dictionaries.
An invalid value stops the handler and returns HTTP 400. Error keys include the parameter name,
JSON property names and zero-based indexes, for example `email`, `body.port` and `body.contacts[2]`.
Null values are skipped. Configure required fields separately. Streaming request bodies
(`IAsyncEnumerable<T>`) need validation as the handler consumes each item.

Decimal and double route and query values use a decimal point without grouping separators.
For example, `?rate=1.5` binds to 1.5 and `?rate=1,5` fails binding.

#### Usage with OpenAPI (.NET 9+)

Use the schema transformer from `StrongOf.AspNetCore.OpenApi` to correctly map strong types in OpenAPI specs:

```csharp
using StrongOf.AspNetCore.OpenApi;

builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer<StrongOfSchemaTransformer>();
});
```

Without the transformer, strong types are described as complex nested objects (e.g. `{ "value": "..." }`). With it, they are documented as their underlying primitive wire type (e.g. `UserId` becomes `string (uuid)` instead of a complex object), and any existing `Value` property is removed from the schema.

| Strong Type | OpenAPI Type | OpenAPI Format |
|-------------|-------------|----------------|
| `StrongGuid<T>` | `string` | `uuid` |
| `StrongString<T>` | `string` | - |
| `StrongInt32<T>` | `integer` | `int32` |
| `StrongInt64<T>` | `integer` | `int64` |
| `StrongDecimal<T>` | `number` | `double` |
| `StrongDouble<T>` | `number` | `double` |
| `StrongBoolean<T>` | `boolean` | - |
| `StrongChar<T>` | `string` | - |
| `StrongDateTime<T>` | `string` | `date-time` |
| `StrongDateTimeOffset<T>` | `string` | `date-time` |
| `StrongTimeSpan<T>` | `string` | `date-span` |

`StrongChar` sets both length limits to 1. `StrongTimeSpan` uses the constant `c` format, for example `"1.02:03:04"`.
The table shows the default mappings. With the `StrongOf.Json` converters for `int`, `long` and
`decimal`, the transformer reports `string` without a numeric format to match the serialized response.
Custom converters can implement `IStrongOfQuotedNumberConverter` to declare the same wire format.

Mapping is resolved via the `IStrong*` marker interfaces, so custom strong types (including those from `StrongOf.Domains` or your own domain assemblies) are covered automatically without additional registration.

### Usage with Entity Framework Core

The adapter uses the EF Core major version matching your [target framework](#build-and-test).
See the [adapter documentation](src/StrongOf.EntityFrameworkCore/readme.md) for NativeAOT limitations.

Install [StrongOf.EntityFrameworkCore](https://NuBrowse.com/packages/StrongOf.EntityFrameworkCore) for first-class EF Core integration with a generic value converter that works for all strong types - no per-type converter classes needed.

```bash
dotnet add package StrongOf.EntityFrameworkCore
```

#### Register Converters Once with `ConfigureConventions` (Recommended)

For most applications, register each strong type once in `ConfigureConventions`. EF Core then applies the converter globally across all entities and `DbSet`s with no per-property configuration required:

```csharp
public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.RegisterStrongOf<UserId, Guid>();
        configurationBuilder.RegisterStrongOf<Email, string>();
        configurationBuilder.RegisterStrongOf<Amount, decimal>();
    }
}
```

`ConfigureConventions` uses EF Core's pre-convention activation path. `StrongOfValueConverter<TStrong, TTarget>` supports this by exposing the public parameterless constructor EF Core expects for `HaveConversion<TConversion>()`.

#### Configure Strong Types in `OnModelCreating`

If you want explicit control over individual properties or want the conversion right next to length, precision, or column-type settings, configure it in `OnModelCreating`:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<User>(entity =>
    {
        entity.Property(e => e.Id)
              .HasStrongOfConversion<UserId, Guid>();

        entity.Property(e => e.Email)
              .HasStrongOfConversion<Email, string>()
              .HasMaxLength(256);
    });

    modelBuilder.Entity<Order>(entity =>
    {
        entity.Property(e => e.Total)
              .HasStrongOfConversion<Amount, decimal>()
              .HasPrecision(18, 2);
    });
}
```

#### LINQ Limitations

EF Core value converters work transparently for CRUD, equality comparisons (`==`, `!=`), and ordering. However, be aware of these limitations:

- **`.Value` in LINQ** - not translatable to SQL. Compare strong types against strong types instead.
- **`Contains` with mixed types** - the list must be the strong type (`UserId`), not the primitive (`Guid`). Use `UserId.From(guids)` to convert.
- **`ToString()` in LINQ** - not translatable. Format client-side after materializing.
- **Aggregations** - may require casting to the nullable primitive type (e.g. `(decimal?)order.Total`).

See the [StrongOf.EntityFrameworkCore readme](src/StrongOf.EntityFrameworkCore/readme.md) for detailed examples and a full compatibility table.

#### Why No Source Generator for EF Core?

The generic `StrongOfValueConverter<TStrong, TTarget>` already eliminates all per-type boilerplate. Combined with `ConfigureConventions`, registration is a single line per type, while `OnModelCreating` remains available when you want more explicit per-property control.

### Usage with FluentValidation

This extension has no package-wide NativeAOT guarantee. Its FluentValidation dependency must be assessed
in the consuming application. Core `IValidatable` and `StrongValidation` helpers require no FluentValidation dependency.

FluentValidation is a great library for validating models; especially popular in the ASP.NET Core world.
Therefore, separate validations are available for `StrongOf` models, which are constantly being expanded.

In order not to forget the namespace, separate methods are available that differ from the default ValidationContext.

```csharp
public class MySubmitModel
{
    // Mandatory properties should be 
    //  marked as not null, but can still be null at 
    //  runtime if no value has been passed.
    public MyStrongString MyUserName { get; set; } = null!;

    public UserId UserId { get; set; } = null!;
}

public class MySubmitModelValidator : AbstractValidator<MySubmitModel>
{
    public MySubmitModelValidator()
    {
        RuleFor(x => x.MyUserName)
            .HasValue() // not NotNull
            .WithMessage("No user name passed.");

        RuleFor(x => x.MyUserName)
            .IsNotNull();

        RuleFor(x => x.UserId)
            .HasNonDefaultValue<MySubmitModel, UserId, Guid>();

        RuleFor(x => x.UserId)
            .ValueMust<MySubmitModel, UserId, Guid>(value => value != Guid.Empty);
    }
}
```

There are also generic rules for all StrongOf types:

```csharp
RuleFor(x => x.SomeStrongValue)
    .IsNotNull();

RuleFor(x => x.SomeStrongValue)
    .HasNonDefaultValue<MyModel, SomeStrongValue, Guid>();

RuleFor(x => x.SomeStrongValue)
    .ValueMust<MyModel, SomeStrongValue, Guid>(value => value != Guid.Empty);
```

These are useful for non-string strong types where `HasValue()` is not expressive enough.

## Migrations

### Migration guide: StrongOf v2 -> v3 (Source Generators)

This section shows how to migrate existing hand-written strong types to the v3 generator-based style.

1. Update NuGet package(s) to v3 (`StrongOf` and optional integration packages).
2. Add `using StrongOf.SourceGeneration;` in files where you declare strong types.
3. Replace hand-written inheritance with attribute + `partial class`.
4. Keep domain-specific behavior in additional partial class bodies.

#### 1) Basic type migration

The hand-written version defines the factory explicitly.

```csharp
using StrongOf;

public sealed class UserId(Guid value) : StrongGuid<UserId>(value), IStrongOf<Guid, UserId>
{
    public static UserId Create(Guid value) => new(value);
}
```

After (v3 / recommended):

```csharp
using StrongOf.SourceGeneration;

[Strong<Guid>]
public partial class UserId;
```

Also valid:

```csharp
using StrongOf.SourceGeneration;

[StrongGuid]
public partial class UserId;
```

#### 2) Keep custom domain methods/validation

If your old type had custom members, keep them in a separate partial body:

```csharp
using StrongOf.SourceGeneration;

[Strong<string>]
public partial class Email;

public partial class Email
{
    public bool LooksLikeEmail() => Value.Contains('@');
}
```

#### 3) Interop for other source generators

If another generator reads the primitive type from the attribute constructor, use `typeof` as your single marker.

```csharp
using StrongOf.SourceGeneration;

[Strong(typeof(Guid))]
public partial class UserId;
```

#### 4) Quick migration checklist

- Replace `public sealed class X(T value) : StrongY<X>(value)` with `[Strong<T>] public partial class X;`
- Remove hand-written static `Create` methods (generator emits them)
- Keep only domain logic in partial class bodies
- Build and run tests to confirm behavior parity

## Native AOT and trimming

Current packages require .NET 9 or later; .NET 8 is no longer a target framework.

`StrongOf` supports NativeAOT and trimming on .NET 9, 10, and 11. Factories dispatch to static
`Create` implementations without reflection or runtime code generation. `StrongOf.Json` and
`StrongOf.Domains` are included in the native smoke test as well.

| Package | NativeAOT scope |
|---------|-----------------|
| `StrongOf` | Supported; AOT and trimming analyzers enabled |
| `StrongOf.Json` | Supported with a generated `JsonSerializerContext` as shown in the [JSON example](#usage-with-json) |
| `StrongOf.Domains` | Supported; platform-dependent operations still depend on OS data such as time zones |
| `StrongOf.SourceGenerators` | Runs at build time, not inside the native application |
| `StrongOf.AspNetCore` | No package-wide guarantee; MVC is unsupported by NativeAOT |
| `StrongOf.EntityFrameworkCore` | No NativeAOT guarantee for the EF Core integration |
| `StrongOf.FluentValidation` | No NativeAOT guarantee for the FluentValidation dependency |

Enable native publishing in your **application**:

```xml
<PropertyGroup>
  <PublishAot>true</PublishAot>
  <JsonSerializerIsReflectionEnabledByDefault>false</JsonSerializerIsReflectionEnabledByDefault>
</PropertyGroup>
```

The supported library projects declare `IsAotCompatible=true`. `Directory.Build.targets` additionally
enables `VerifyReferenceAotCompatibility` for their .NET 10+ targets. This is a metadata check (`IL3058`),
not a replacement for AOT code analysis or native execution. Older framework reference assemblies do not
carry the metadata introduced in .NET 10, so that additional check is not enabled for .NET 9.
The Roslyn generator and test projects are not marked as runtime AOT libraries.

CI publishes and runs the [NativeAOT example](samples/StrongOf.NativeAot/readme.md) for .NET 9, 10, and 11
on Windows x64 and Linux x64, with compiler/linker warnings as errors and JSON reflection disabled.
It roots the Core, Json and Domains assemblies to analyze unused library code as well. Other platforms and
the ASP.NET Core, EF Core and FluentValidation integrations are outside this native test's coverage.

## Build and test

Build with the stable .NET SDK 11.0.100 pinned in `global.json` (C# 15).
Running the complete test suite also requires the .NET 9 and .NET 10 runtimes.
Framework dependencies are selected per target framework:

| Target framework | ASP.NET Core OpenAPI / TestHost | EF Core / InMemory | Microsoft.OpenApi |
| --- | --- | --- | --- |
| `net9.0` | 9.0.23 | 9.0.23 | 1.6.31 |
| `net10.0` | 10.0.15 | 10.0.15 | 2.13.0 |
| `net11.0` | 11.0.0 | 11.0.0 | 3.11.0 |

`net9.0` remains available for compatibility; Microsoft's support ended on November 10, 2026.
The source generator targets `netstandard2.0` and compiles against Roslyn 4.12.0 for compatibility with .NET 9 SDK hosts.
BenchmarkDotNet uses the 0.16 preview line for its .NET 11 runtime support.

```sh
dotnet build -c Release
dotnet test -c Release --no-build
```

[PR validation](.github/workflows/pr-validation.yml) runs for pull requests targeting `main` when they
are opened, reopened, updated with new commits or marked ready for review. GitHub shows the job as
skipped while the PR is a draft. Marking it ready starts validation without another push.

CI requires **100% line and branch coverage** across the six runtime packages and the source generator.
After a Release build, run the following command in place of `dotnet test` to check coverage locally.

```sh
pwsh -File tools/Test-Coverage.ps1 -NoBuild
```

The script merges coverage across .NET 9, 10 and 11 and writes individual reports under `TestResults/`.
To include the build, omit `-NoBuild` or run `just test-cov`.

## Release

Published packages and release notes are available on [GitHub Releases](https://github.com/BenjaminAbt/StrongOf/releases).

## Benchmark

List the available benchmarks, then use a filter to run a subset in Release mode.

```sh
dotnet run --project perf/StrongOf.Benchmarks -c Release -f net11.0 -- --list flat
dotnet run --project perf/StrongOf.Benchmarks -c Release -f net11.0 -- --filter '*StrongTextBenchmark*'
```

[StrongTextBenchmark](perf/StrongOf.Benchmarks/StrongParse/StrongTextBenchmark.cs) measures execution time
and allocations for IP and MAC address validation, MAC normalization and comparison, JSON parsing and other
text operations. Use the same hardware, runtime and filter when comparing changes.

<details>
<summary>Historical construction benchmarks (.NET 8 through .NET 11 Preview 3)</summary>

```shell
BenchmarkDotNet v0.16.0-nightly.20260501.510, Windows 10 (10.0.19045.7184/22H2/2022Update)
AMD Ryzen 9 9950X 4.30GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61,64 GB Total, 37,06 GB Available
.NET SDK 11.0.100-preview.3.26207.106
  [Host]     : .NET 11.0.0 (11.0.0-preview.3.26207.106, 11.0.26.20806), X64 RyuJIT x86-64-v4
  Job-AZESIF : .NET 8.0.26 (8.0.26, 8.0.2626.16921), X64 RyuJIT x86-64-v4
  Job-YNJDZW : .NET 9.0.15 (9.0.15, 9.0.1526.17522), X64 RyuJIT x86-64-v4
  Job-GVKUBM : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v4
  Job-IHFIKV : .NET 11.0.0 (11.0.0-preview.3.26207.106, 11.0.26.20806), X64 RyuJIT x86-64-v4


| Method      | Runtime   | Mean     | Error     | StdDev    | Ratio | Gen0   | Allocated |
|------------ |---------- |---------:|----------:|----------:|------:|-------:|----------:|
| Guid_New    | .NET 8.0  | 2.171 ns | 0.0414 ns | 0.0425 ns |  1.09 | 0.0019 |      32 B |
| Guid_New    | .NET 9.0  | 2.015 ns | 0.0222 ns | 0.0197 ns |  1.01 | 0.0019 |      32 B |
| Guid_New    | .NET 10.0 | 1.996 ns | 0.0222 ns | 0.0174 ns |  1.00 | 0.0019 |      32 B |
| Guid_New    | .NET 11.0 | 2.028 ns | 0.0379 ns | 0.0405 ns |  1.02 | 0.0019 |      32 B |
|             |           |          |           |           |       |        |           |
| Guid_From   | .NET 8.0  | 2.320 ns | 0.0462 ns | 0.0759 ns |  1.09 | 0.0019 |      32 B |
| Guid_From   | .NET 9.0  | 2.130 ns | 0.0360 ns | 0.0337 ns |  1.00 | 0.0019 |      32 B |
| Guid_From   | .NET 10.0 | 2.121 ns | 0.0166 ns | 0.0139 ns |  1.00 | 0.0019 |      32 B |
| Guid_From   | .NET 11.0 | 2.103 ns | 0.0250 ns | 0.0233 ns |  0.99 | 0.0019 |      32 B |
|             |           |          |           |           |       |        |           |
| Int32_New   | .NET 8.0  | 1.930 ns | 0.0382 ns | 0.0408 ns |  1.01 | 0.0014 |      24 B |
| Int32_New   | .NET 9.0  | 1.901 ns | 0.0277 ns | 0.0246 ns |  1.00 | 0.0014 |      24 B |
| Int32_New   | .NET 10.0 | 1.906 ns | 0.0236 ns | 0.0209 ns |  1.00 | 0.0014 |      24 B |
| Int32_New   | .NET 11.0 | 1.884 ns | 0.0121 ns | 0.0101 ns |  0.99 | 0.0014 |      24 B |
|             |           |          |           |           |       |        |           |
| Int32_From  | .NET 8.0  | 1.938 ns | 0.0379 ns | 0.0556 ns |  0.96 | 0.0014 |      24 B |
| Int32_From  | .NET 9.0  | 1.897 ns | 0.0337 ns | 0.0316 ns |  0.94 | 0.0014 |      24 B |
| Int32_From  | .NET 10.0 | 2.017 ns | 0.0275 ns | 0.0257 ns |  1.00 | 0.0014 |      24 B |
| Int32_From  | .NET 11.0 | 1.881 ns | 0.0150 ns | 0.0133 ns |  0.93 | 0.0014 |      24 B |
|             |           |          |           |           |       |        |           |
| Int64_New   | .NET 8.0  | 1.938 ns | 0.0357 ns | 0.0334 ns |  1.03 | 0.0014 |      24 B |
| Int64_New   | .NET 9.0  | 1.880 ns | 0.0141 ns | 0.0125 ns |  1.00 | 0.0014 |      24 B |
| Int64_New   | .NET 10.0 | 1.888 ns | 0.0312 ns | 0.0291 ns |  1.00 | 0.0014 |      24 B |
| Int64_New   | .NET 11.0 | 1.889 ns | 0.0371 ns | 0.0397 ns |  1.00 | 0.0014 |      24 B |
|             |           |          |           |           |       |        |           |
| Int64_From  | .NET 8.0  | 1.917 ns | 0.0316 ns | 0.0296 ns |  1.01 | 0.0014 |      24 B |
| Int64_From  | .NET 9.0  | 1.886 ns | 0.0300 ns | 0.0266 ns |  0.99 | 0.0014 |      24 B |
| Int64_From  | .NET 10.0 | 1.903 ns | 0.0346 ns | 0.0323 ns |  1.00 | 0.0014 |      24 B |
| Int64_From  | .NET 11.0 | 1.888 ns | 0.0293 ns | 0.0259 ns |  0.99 | 0.0014 |      24 B |
|             |           |          |           |           |       |        |           |
| String_New  | .NET 8.0  | 1.930 ns | 0.0368 ns | 0.0394 ns |  1.02 | 0.0014 |      24 B |
| String_New  | .NET 9.0  | 1.911 ns | 0.0270 ns | 0.0225 ns |  1.01 | 0.0014 |      24 B |
| String_New  | .NET 10.0 | 1.890 ns | 0.0192 ns | 0.0180 ns |  1.00 | 0.0014 |      24 B |
| String_New  | .NET 11.0 | 1.892 ns | 0.0257 ns | 0.0240 ns |  1.00 | 0.0014 |      24 B |
|             |           |          |           |           |       |        |           |
| String_From | .NET 8.0  | 1.934 ns | 0.0377 ns | 0.0370 ns |  1.03 | 0.0014 |      24 B |
| String_From | .NET 9.0  | 1.893 ns | 0.0267 ns | 0.0223 ns |  1.01 | 0.0014 |      24 B |
| String_From | .NET 10.0 | 1.878 ns | 0.0212 ns | 0.0188 ns |  1.00 | 0.0014 |      24 B |
| String_From | .NET 11.0 | 1.876 ns | 0.0322 ns | 0.0251 ns |  1.00 | 0.0014 |      24 B |
```

</details>

## Samples

The [Native AOT sample](samples/StrongOf.NativeAot/readme.md) demonstrates generated types, JSON serialization and native publishing.

## FAQ

**Why does StrongOf use classes?**

Wrappers inherit their parsing, equality and conversion behavior from base classes such as `StrongGuid<T>`.
Structs and records cannot inherit from these classes. The generator reports `STRONG006` for records.

## Maintained

[Benjamin Abt](https://benjamin-abt.com)

## Contributing

See the [contributing guide](CONTRIBUTING.md) and the [Contributor License Agreement](CLA.md) before opening a pull request.

## License

[MIT](LICENSE)
