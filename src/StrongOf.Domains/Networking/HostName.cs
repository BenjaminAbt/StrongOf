// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace StrongOf.Domains.Networking;

/// <summary>
/// Represents a strongly-typed network host name.
/// </summary>
/// <remarks>
/// <para>
/// This type wraps a string value representing a network host name (DNS name).
/// </para>
/// <para>
/// Equality is case-insensitive because DNS host labels are case-insensitive by specification.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// HostName host = new("www.example.com");
/// bool isValid = host.IsValidFormat();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<HostName>))]
[StrongString]
public sealed partial class HostName : IValidatable, IEquatable<HostName>
{
    /// <summary>
    /// Maximum length for a valid hostname.
    /// </summary>
    public const int MaxLength = 253;

    /// <summary>
    /// Maximum length for a single label (part between dots).
    /// </summary>
    public const int MaxLabelLength = 63;

    /// <summary>
    /// Regular expression pattern for validating hostnames.
    /// </summary>
    /// <remarks>
    /// Enforces per-label constraints: 1-63 characters and no leading/trailing hyphen.
    /// </remarks>
    [GeneratedRegex(@"\A(?!-)[A-Za-z0-9-]{1,63}(?<!-)(?:\.(?!-)[A-Za-z0-9-]{1,63}(?<!-))*\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex HostNameRegex();

    /// <summary>
    /// Validates whether the hostname has a valid format according to RFC 1123.
    /// </summary>
    /// <remarks>
    /// This method validates syntax only and does not perform DNS resolution.
    /// </remarks>
    /// <returns><c>true</c> if the hostname format is valid; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// HostName host = new("www.example.com");
    /// bool isValid = host.IsValidFormat(); // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => !string.IsNullOrWhiteSpace(Value) &&
           Value.Length <= MaxLength &&
           HostNameRegex().IsMatch(Value);

    /// <summary>
    /// Gets the hostname in lowercase format.
    /// </summary>
    /// <returns>The hostname in lowercase.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string ToLowerCase()
        => Value.ToLowerInvariant();

    /// <summary>
    /// Gets the top-level domain (TLD) of the hostname.
    /// </summary>
    /// <returns>The TLD, or an empty string if not found.</returns>
    /// <example>
    /// <code>
    /// HostName host = new("www.example.com");
    /// string tld = host.GetTopLevelDomain(); // "com"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetTopLevelDomain()
    {
        int lastDot = Value.LastIndexOf(".", StringComparison.Ordinal);
        // Single-label hosts have no explicit TLD in this representation.
        return lastDot >= 0 ? Value[(lastDot + 1)..] : string.Empty;
    }

    /// <summary>
    /// Determines whether this instance equals the specified <paramref name="other"/> value.
    /// </summary>
    /// <param name="other">The value to compare with this instance.</param>
    /// <returns><see langword="true"/> if the values are equal; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Comparison is case-insensitive because HostName is defined as case-insensitive by its specification.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(HostName? other)
        => other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override int CompareValue(string other)
        => string.Compare(Value, other, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
        => obj is HostName other && Equals(other);

    /// <inheritdoc />
    /// <remarks>Hash code is case-insensitive to match <see cref="Equals(HostName?)"/>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
        => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determines whether two instances are equal using the same case-insensitive rules as <see cref="Equals(HostName?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if both are <see langword="null"/> or represent the same value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(HostName? left, HostName? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Determines whether two instances are not equal using the same case-insensitive rules as <see cref="Equals(HostName?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if the instances represent different values; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(HostName? left, HostName? right)
        => !(left == right);

    /// <summary>
    /// Tries to create a new instance if <paramref name="value"/> satisfies the format constraint.
    /// </summary>
    /// <param name="value">The input string to validate and wrap.</param>
    /// <param name="result">
    /// When this method returns, contains the created instance if the format is valid;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the value is non-null and passes <see cref="IsValidFormat"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryCreate(string? value, [NotNullWhen(true)] out HostName? result)
    {
        if (value is not null)
        {
            HostName candidate = new(value);
            if (candidate.IsValidFormat())
            {
                result = candidate;
                return true;
            }
        }
        result = null;
        return false;
    }
}
