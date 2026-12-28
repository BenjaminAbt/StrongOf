# StrongOf.Domains

Predefined strongly-typed domain models based on [StrongOf](https://NuBrowse.com/packages/StrongOf) for common use cases.

The namespace structure is deliberately designed so that namespace names do **not** collide with common class names you might use in your own codebase (e.g. `Address`, `Person`, `Network`).

## NativeAOT

This package enables AOT/trimming analysis and is included in the
[native smoke test](https://github.com/BenjaminAbt/StrongOf/tree/main/samples/StrongOf.NativeAot).
Domain factories and generated regular expressions do not require runtime code generation.
Operations such as time-zone lookup still depend on the operating system's data.

For JSON, domain types are already compiled, so property-level StrongOf.Json converters may be used
alongside a generated `JsonSerializerContext`. See the
[JSON example](https://github.com/BenjaminAbt/StrongOf/blob/main/src/StrongOf.Json/readme.md).

## Available Domain Types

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

## Recommended: Global Usings

Add a single `GlobalUsings.cs` to your project to avoid per-file using directives:

```csharp
// GlobalUsings.cs
global using StrongOf.Domains.Identity;
global using StrongOf.Domains.People;
global using StrongOf.Domains.Postal;
global using StrongOf.Domains.Geography;
global using StrongOf.Domains.Networking;
global using StrongOf.Domains.Finance;
global using StrongOf.Domains.Commerce;
global using StrongOf.Domains.Localization;
global using StrongOf.Domains.Measurement;
global using StrongOf.Domains.Media;
global using StrongOf.Domains.Software;
```

## Key Features

- **Format validation** via `IsValidFormat()` for types with format constraints (e.g. `EmailAddress`, `CountryCode`, `Iban`)
- **Safe factory** via `TryCreate(string?, out T?)` - returns `false` instead of creating an invalid instance
- **Range validation** via `IsValidRange()` for numeric and geographic types
- **Conversion helpers** e.g. `ToMeters()`, `ToFahrenheit()`, `ToKelvin()`, `ToCultureInfo()`, `TryGetTimeZone()`
- **Case-insensitive equality, hashing and ordering** for `CountryCode`, `CurrencyCode`, `LanguageCode`, `Locale`, `FileExtension`, `MimeType`, `HostName` and `MacAddress`

## Usage

```csharp
using StrongOf.Domains.Finance;
using StrongOf.Domains.Geography;
using StrongOf.Domains.Measurement;
using StrongOf.Domains.Networking;
using StrongOf.Domains.Postal;

// Create domain objects
EmailAddress email = new("user@example.com");
bool isValidEmail = email.IsValidFormat();

// Safe factory - does not create an invalid instance
bool created = EmailAddress.TryCreate("bad-input", out EmailAddress? result); // false

CountryCode country = new("US");
CurrencyCode currency = new("USD");
GeoCoordinate berlin = GeoCoordinate.From(52.52m, 13.405m);
bool inRange = berlin.IsValidRange();

// Temperature conversion
TemperatureCelsius temp = new(100m);
decimal fahrenheit = temp.ToFahrenheit(); // 212
```

## Validation and comparison

Constructors and `From` preserve the supplied value. Use `TryCreate` to validate text input.

- `IpAddress` requires four decimal octets for IPv4. Short forms such as `127.1` and leading zeros such as `010.0.0.1` are rejected.
- `MacAddress` accepts 12 hexadecimal digits or six pairs joined consistently by `:` or `-`. All three forms identify the same address in `HashSet<MacAddress>` and `SortedSet<MacAddress>`. `GetNormalized()` returns uppercase pairs separated by colons for valid input.
- `Iban.TryCreate` checks the structure. Use `IsValidChecksum()` for the separate mod-97 check.

```csharp
using StrongOf.Domains.Finance;

string input = "DE89 3704 0044 0532 0130 00";
bool valid = Iban.TryCreate(input, out Iban? iban) && iban.IsValidChecksum();
Console.WriteLine(valid); // True
```

`SemVer` sorts numeric components by magnitude and prereleases before releases.
Use `ComparePrecedenceTo` to ignore build metadata. Default ordering breaks ties by exact spelling
so distinct builds remain separate keys in sorted collections. Unchecked invalid versions sort
before valid ones in ordinal order.

## Installation

```bash
dotnet add package StrongOf.Domains
```
