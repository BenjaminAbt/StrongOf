// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace StrongOf.AspNetCore.MinimalApis;

/// <summary>
/// Provides extension methods for configuring StrongOf validation on Minimal API endpoints.
/// </summary>
public static class StrongOfEndpointExtensions
{
    /// <summary>
    /// Adds StrongOf validation to the endpoint, which validates all <see cref="IValidatable"/> parameters
    /// before execution and returns a <c>400 Bad Request</c> validation problem keyed by parameter name.
    /// </summary>
    /// <remarks>
    /// The handler signature is inspected once when the endpoint is built. Endpoints without
    /// <see cref="IValidatable"/> parameters get no filter and therefore no per-request overhead.
    /// </remarks>
    /// <param name="builder">The route handler builder to configure.</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    /// <example>
    /// <code>
    /// app.MapPost("/users", (EmailAddress email) => Results.Ok(email))
    ///    .WithStrongOfValidation();
    /// </code>
    /// </example>
    public static RouteHandlerBuilder WithStrongOfValidation(this RouteHandlerBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.AddEndpointFilterFactory(StrongOfValidationFilter.Create);
    }
}
