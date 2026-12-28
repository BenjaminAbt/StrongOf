// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Networking;

/// <summary>
/// Represents a strongly-typed URL.
/// </summary>
/// <remarks>
/// <para>
/// This type wraps a string value representing a URL/URI.
/// It provides methods to validate and parse URL components.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// Url url = new("https://example.com/path?query=value");
/// bool isValid = url.IsValidFormat();
/// string host = url.GetHost();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<Url>))]
[StrongString]
public sealed partial class Url : IValidatable
{
    // Sentinel for "parsed, but not an absolute URI"; null means "not parsed yet".
    private static readonly object s_invalid = new();

    // Uri parsing is expensive and Uri is immutable, so the result is parsed once and shared.
    // Concurrent first calls may parse twice, which is harmless; reference writes are atomic.
    private object? _parsed;

    private Uri? GetUri()
        => (_parsed ??= Uri.TryCreate(Value, UriKind.Absolute, out Uri? uri) ? uri : s_invalid) as Uri;

    /// <summary>
    /// Validates whether the URL has a valid format.
    /// </summary>
    /// <returns><c>true</c> if the URL format is valid; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// Url url = new("https://example.com");
    /// bool isValid = url.IsValidFormat(); // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsHttpUri(GetUri());

    private static bool IsHttpUri(Uri? uri)
        => uri is not null &&
           (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Validates whether the URL is a valid absolute URI.
    /// </summary>
    /// <returns><c>true</c> if the URL is a valid absolute URI; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsAbsoluteUri()
        => GetUri() is not null;

    /// <summary>
    /// Gets the host part of the URL.
    /// </summary>
    /// <returns>The host, or an empty string if the URL is invalid.</returns>
    /// <example>
    /// <code>
    /// Url url = new("https://example.com/path");
    /// string host = url.GetHost(); // "example.com"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetHost()
        => GetUri()?.Host ?? string.Empty;

    /// <summary>
    /// Gets the scheme (protocol) of the URL.
    /// </summary>
    /// <returns>The scheme (e.g., "https"), or an empty string if the URL is invalid.</returns>
    /// <example>
    /// <code>
    /// Url url = new("https://example.com");
    /// string scheme = url.GetScheme(); // "https"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetScheme()
        => GetUri()?.Scheme ?? string.Empty;

    /// <summary>
    /// Gets the path component of the URL.
    /// </summary>
    /// <returns>The path, or an empty string if the URL is invalid.</returns>
    /// <example>
    /// <code>
    /// Url url = new("https://example.com/api/users");
    /// string path = url.GetPath(); // "/api/users"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetPath()
        => GetUri()?.AbsolutePath ?? string.Empty;

    /// <summary>
    /// Converts the URL string to a <see cref="Uri"/> object.
    /// </summary>
    /// <returns>A <see cref="Uri"/> object, or <c>null</c> if the URL is invalid.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Uri? ToUri()
        => GetUri();

    /// <summary>
    /// Tries to create a new instance if <paramref name="value"/> satisfies <see cref="IsValidFormat"/>.
    /// </summary>
    /// <param name="value">The value to validate and wrap.</param>
    /// <param name="result">
    /// When this method returns, contains the created instance if the value is valid;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the value is non-null and passes <see cref="IsValidFormat"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryCreate(string? value, [NotNullWhen(true)] out Url? result)
    {
        result = !string.IsNullOrWhiteSpace(value) && Uri.TryCreate(value, UriKind.Absolute, out Uri? uri) && IsHttpUri(uri)
            ? new(value) { _parsed = uri }
            : null;
        return result is not null;
    }
}
