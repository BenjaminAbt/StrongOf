# StrongOf.AspNetCore

ASP.NET Core integration for [StrongOf](https://NuBrowse.com/packages/StrongOf) types. Includes MVC model binders, Minimal API validation, and OpenAPI schema transformation.

## NativeAOT boundary

This extension package has no package-wide NativeAOT guarantee. The core `StrongOf` package is independently
AOT-compatible. ASP.NET Core MVC is not supported by NativeAOT; neither explicit model binders nor disabling
warnings changes that framework limitation.

Assembly-scanning registration is annotated with `RequiresUnreferencedCode`, and registration that constructs
closed generic binder types at runtime is annotated with `RequiresDynamicCode`. Prefer explicit binder mappings
for predictable registration in MVC applications. These mappings do not make MVC NativeAOT-compatible.

Minimal API applications have a different deployment model. Use the ASP.NET Core NativeAOT template,
generated request delegates, and generated JSON metadata for all request/response types. The examples below
show integration API usage, not a complete AOT application. User-defined strong types freshly generated in
that application also need the explicit type-level JSON converter described in the
[JSON documentation](https://github.com/BenjaminAbt/StrongOf/blob/main/src/StrongOf.Json/readme.md).
OpenAPI and other ASP.NET Core dependencies must be evaluated separately for the selected version.

See [ASP.NET Core's compatibility table](https://learn.microsoft.com/aspnet/core/fundamentals/native-aot).

## Installation

```bash
dotnet add package StrongOf.AspNetCore
```

## MVC Model Binders (`StrongOf.AspNetCore.Mvc`)

Enables route values, query strings, and form fields to be automatically parsed into strong types.

### Available Binders

| Binder | For |
|--------|-----|
| `StrongGuidBinder<T>` | `StrongGuid<T>` types |
| `StrongStringBinder<T>` | `StrongString<T>` types |
| `StrongInt32Binder<T>` | `StrongInt32<T>` types |
| `StrongInt64Binder<T>` | `StrongInt64<T>` types |
| `StrongDecimalBinder<T>` | `StrongDecimal<T>` types |
| `StrongDoubleBinder<T>` | `StrongDouble<T>` types |
| `StrongCharBinder<T>` | `StrongChar<T>` types |
| `StrongBooleanBinder<T>` | `StrongBoolean<T>` types |
| `StrongDateTimeBinder<T>` | `StrongDateTime<T>` types |
| `StrongDateTimeOffsetBinder<T>` | `StrongDateTimeOffset<T>` types |
| `StrongTimeSpanBinder<T>` | `StrongTimeSpan<T>` types |

### Setup

Register the built-in StrongOf model binder provider in your ASP.NET Core startup.
For most applications, passing the StrongOf model types directly is the simplest option:

```csharp
using StrongOf.AspNetCore.Mvc;
using StrongOf.Domains.Networking;

// Program.cs
builder.Services.AddControllers(options =>
    options.AddStrongOfModelBinderProvider(
        typeof(UserId),
        typeof(EmailAddress)));
```

If you want to register all StrongOf types from one or more assemblies, you can scan them automatically:

```csharp
using StrongOf.AspNetCore.Mvc;

builder.Services.AddControllers(options =>
    options.AddStrongOfModelBinderProviderFromAssemblies(typeof(UserId).Assembly));
```

The explicit `Dictionary<Type, Type>` overload remains available when you need full manual control.

The binder treats missing or blank input as absent. When a nonblank value fails to parse, the
binder adds an error to `ModelState` under the field name.

### Custom Binders

For a GUID-backed `UserId`, this binder accepts only the 32-digit hexadecimal `N` format.

```csharp
using Microsoft.AspNetCore.Mvc.ModelBinding;
using StrongOf.AspNetCore.Mvc;

public sealed class CompactUserIdBinder : StrongOfBinder
{
    public override bool TryHandle(string value, out ModelBindingResult result)
    {
        if (Guid.TryParseExact(value, "N", out Guid id))
        {
            result = ModelBindingResult.Success(new UserId(id));
            return true;
        }
        result = ModelBindingResult.Failed();
        return false;
    }
}
```

Register the custom binder through the explicit mapping overload.

```csharp
using StrongOf.AspNetCore.Mvc;

builder.Services.AddControllers(options =>
    options.AddStrongOfModelBinderProvider(new Dictionary<Type, Type>
    {
        [typeof(UserId)] = typeof(CompactUserIdBinder)
    }));
```

## Minimal APIs (`StrongOf.AspNetCore.MinimalApis`)

All strong types implement `IParsable<TSelf>` and work as route/query parameters in Minimal APIs out of the box.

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

## OpenAPI Schema Transformer (`StrongOf.AspNetCore.OpenApi`)

> Requires .NET 9.0 or later

Maps strong types to their underlying primitive types in OpenAPI documentation,
so API schemas show `string (uuid)` instead of a complex object for `UserId`.

```csharp
using StrongOf.AspNetCore.OpenApi;

builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer<StrongOfSchemaTransformer>();
});
```

### Type Mappings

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

Mapping is resolved via the `IStrong*` marker interfaces, so custom strong types are covered automatically without additional registration.

## GitHub

See https://github.com/BenjaminAbt/StrongOf
