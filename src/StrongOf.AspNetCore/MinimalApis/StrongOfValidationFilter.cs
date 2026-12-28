// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;

namespace StrongOf.AspNetCore.MinimalApis;

/// <summary>
/// An endpoint filter that validates <see cref="IValidatable"/> strong type parameters
/// before the endpoint handler is invoked.
/// </summary>
/// <remarks>
/// <para>
/// When added to a Minimal API endpoint, this filter inspects all arguments for
/// <see cref="IValidatable"/> implementations and returns a <c>400 Bad Request</c>
/// validation problem (RFC 9457) listing every argument that fails validation.
/// </para>
/// <para>
/// Prefer <see cref="StrongOfEndpointExtensions.WithStrongOfValidation"/>: it inspects the handler
/// signature and JSON body contract once at startup, skips endpoints without validation checks
/// and reports errors under the parameter names.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// app.MapPost("/users", (EmailAddress email) => Results.Ok(email))
///    .AddEndpointFilter&lt;StrongOfValidationFilter&gt;();
/// </code>
/// </example>
public sealed class StrongOfValidationFilter : IEndpointFilter
{
    /// <inheritdoc />
    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        HttpContext http = context.HttpContext;
        Type? bodyType = http.GetEndpoint()?.Metadata.GetMetadata<IAcceptsMetadata>()?.RequestType;

        // Index loop: enumerating IList<object?> through foreach would allocate an enumerator per request.
        IList<object?> arguments = context.Arguments;
        Dictionary<string, string[]>? errors = null;
        for (int i = 0; i < arguments.Count; i++)
        {
            object? argument = arguments[i];
            if (bodyType is not null && bodyType.IsInstanceOfType(argument))
            {
                JsonBodyValidation.Create(bodyType, http.RequestServices)?.Validate(argument, bodyType.Name, ref errors);
            }
            else if (argument is IValidatable validatable && !validatable.IsValidFormat())
            {
                AddError(validatable, validatable.GetType().Name, ref errors);
            }
        }

        return errors is null ? next(context) : ValueTask.FromResult<object?>(TypedResults.ValidationProblem(errors));
    }

    /// <summary>
    /// Builds a filter for validatable parameters and JSON request bodies.
    /// </summary>
    /// <param name="factoryContext">The endpoint filter factory context.</param>
    /// <param name="bodyType">The request body type inferred by ASP.NET Core.</param>
    /// <param name="next">The next filter in the pipeline.</param>
    /// <returns><paramref name="next"/> itself if the handler has no validatable parameters; otherwise, a validating filter.</returns>
    internal static EndpointFilterDelegate Create(EndpointFilterFactoryContext factoryContext, EndpointFilterDelegate next, Type? bodyType)
    {
        ParameterInfo[] parameters = factoryContext.MethodInfo.GetParameters();
        List<ValidatedParameter>? validated = null;
        for (int i = 0; i < parameters.Length; i++)
        {
            Type parameterType = parameters[i].ParameterType;
            JsonBodyValidation? body = parameterType == bodyType
                ? JsonBodyValidation.Create(parameterType, factoryContext.ApplicationServices)
                : null;
            if (body is not null || typeof(IValidatable).IsAssignableFrom(parameterType))
            {
                string name = parameters[i].Name ?? parameterType.Name;
                validated ??= [];
                validated.Add(new ValidatedParameter(i, name, body));
            }
        }

        // No validatable parameters: no per-request cost at all.
        if (validated is null)
        {
            return next;
        }

        ValidatedParameter[] checks = [.. validated];
        return context =>
        {
            IList<object?> arguments = context.Arguments;
            Dictionary<string, string[]>? errors = null;
            foreach (ValidatedParameter check in checks)
            {
                object? argument = arguments[check.Index];
                if (check.Body is not null)
                {
                    check.Body.Validate(argument, check.Name, ref errors);
                }
                else if (argument is IValidatable validatable && !validatable.IsValidFormat())
                {
                    AddError(validatable, check.Name, ref errors);
                }
            }

            return errors is null ? next(context) : ValueTask.FromResult<object?>(TypedResults.ValidationProblem(errors));
        };
    }

    internal static void AddError(IValidatable value, string key, ref Dictionary<string, string[]>? errors)
    {
        errors ??= new Dictionary<string, string[]>(StringComparer.Ordinal);
        errors[key] = [$"Invalid value for {value.GetType().Name}."];
    }

    private readonly record struct ValidatedParameter(int Index, string Name, JsonBodyValidation? Body);
}
