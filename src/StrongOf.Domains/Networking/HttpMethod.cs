// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Collections.Frozen;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Networking;

/// <summary>
/// Represents a strongly-typed HTTP method string (e.g. GET, POST, PUT, DELETE).
/// </summary>
/// <remarks>
/// <para>
/// Use <see cref="IsStandard"/> to verify that the value is one of the nine standard HTTP/1.1 methods.
/// The comparison is case-insensitive.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// HttpMethod method = new("GET");
/// bool isStandard = method.IsStandard(); // true
/// string upper = method.ToUpperCase();   // "GET"
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<HttpMethod>))]
[StrongString]
public sealed partial class HttpMethod : IValidatable
{
    private static readonly FrozenSet<string> s_standardMethods = FrozenSet.Create(
        StringComparer.OrdinalIgnoreCase,
        "GET", "POST", "PUT", "PATCH", "DELETE", "HEAD", "OPTIONS", "TRACE", "CONNECT");

    /// <summary>
    /// Determines whether the HTTP method is a standard method.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if the value is non-empty and equals one of:
    /// GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS, TRACE, CONNECT (case-insensitive);
    /// otherwise, <see langword="false"/>.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsStandard()
        => !string.IsNullOrWhiteSpace(Value) && s_standardMethods.Contains(Value);

    /// <summary>
    /// Validates whether the HTTP method is a recognized standard method.
    /// </summary>
    /// <returns><see langword="true"/> if the method is a standard HTTP method; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsStandard();

    /// <summary>
    /// Returns the method in uppercase.
    /// </summary>
    /// <returns>The HTTP method string converted to uppercase invariant culture.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string ToUpperCase()
        => Value.ToUpperInvariant();

    /// <summary>
    /// Tries to create a new instance if <paramref name="value"/> satisfies <see cref="IsValidFormat"/>.
    /// </summary>
    /// <param name="value">The value to validate and wrap.</param>
    /// <param name="result">
    /// When this method returns, contains the created instance if the value is valid;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the value is non-null and passes <see cref="IsValidFormat"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryCreate(string? value, [NotNullWhen(true)] out HttpMethod? result)
    {
        if (value is null)
        {
            result = null;
            return false;
        }

        HttpMethod candidate = new(value);
        result = candidate.IsValidFormat() ? candidate : null;
        return result is not null;
    }
}
