// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Reflection;
using Microsoft.AspNetCore.Http;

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
/// signature once at startup, skips endpoints without <see cref="IValidatable"/> parameters entirely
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

        // Index loop: enumerating IList<object?> through foreach would allocate an enumerator per request.
        IList<object?> arguments = context.Arguments;
        Dictionary<string, string[]>? errors = null;
        for (int i = 0; i < arguments.Count; i++)
        {
            if (arguments[i] is IValidatable validatable && !validatable.IsValidFormat())
            {
                Type type = validatable.GetType();
                AddError(ref errors, type.Name, type);
            }
        }

        return errors is null ? next(context) : ValueTask.FromResult<object?>(TypedResults.ValidationProblem(errors));
    }

    /// <summary>
    /// Builds a filter for the endpoint described by <paramref name="factoryContext"/> that validates only the
    /// parameters whose declared type implements <see cref="IValidatable"/>.
    /// </summary>
    /// <param name="factoryContext">The endpoint filter factory context.</param>
    /// <param name="next">The next filter in the pipeline.</param>
    /// <returns><paramref name="next"/> itself if the handler has no validatable parameters; otherwise, a validating filter.</returns>
    internal static EndpointFilterDelegate Create(EndpointFilterFactoryContext factoryContext, EndpointFilterDelegate next)
    {
        ParameterInfo[] parameters = factoryContext.MethodInfo.GetParameters();
        List<ValidatedParameter>? validated = null;
        for (int i = 0; i < parameters.Length; i++)
        {
            Type parameterType = parameters[i].ParameterType;
            if (typeof(IValidatable).IsAssignableFrom(parameterType))
            {
                string name = parameters[i].Name ?? parameterType.Name;
                validated ??= [];
                validated.Add(new ValidatedParameter(i, name));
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
                if (arguments[check.Index] is IValidatable validatable && !validatable.IsValidFormat())
                {
                    AddError(ref errors, check.Name, validatable.GetType());
                }
            }

            return errors is null ? next(context) : ValueTask.FromResult<object?>(TypedResults.ValidationProblem(errors));
        };
    }

    private static void AddError(ref Dictionary<string, string[]>? errors, string key, Type type)
    {
        errors ??= new Dictionary<string, string[]>(StringComparer.Ordinal);
        errors[key] = [$"Invalid value for {type.Name}."];
    }

    private readonly record struct ValidatedParameter(int Index, string Name);
}
