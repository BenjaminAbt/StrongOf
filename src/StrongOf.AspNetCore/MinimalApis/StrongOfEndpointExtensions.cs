// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;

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
    /// The handler signature and JSON request contract are inspected at startup.
    /// Errors in a request body include the JSON property names and collection indexes.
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
        builder.Add(endpoint => endpoint.FilterFactories.Add((context, next) =>
        {
            Type? bodyType = endpoint.Metadata.OfType<IAcceptsMetadata>().LastOrDefault()?.RequestType;
            return StrongOfValidationFilter.Create(context, next, bodyType);
        }));
        return builder;
    }
}
