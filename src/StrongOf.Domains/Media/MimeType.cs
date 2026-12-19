// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace StrongOf.Domains.Media;

/// <summary>
/// Represents a strongly-typed MIME type (e.g. <c>application/json</c>, <c>text/html</c>).
/// </summary>
/// <remarks>
/// <para>
/// A valid MIME type consists of a type and subtype separated by <c>/</c>.
/// Equality and hash code comparisons are case-insensitive per RFC 2045.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// MimeType mime = new("application/json");
/// bool valid   = mime.IsValidFormat(); // true
/// string type  = mime.GetTypePart();   // "application"
/// string sub   = mime.GetSubtypePart(); // "json"
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<MimeType>))]
[StrongString]
public sealed partial class MimeType : IValidatable, IEquatable<MimeType>
{
    [GeneratedRegex(@"\A[A-Za-z0-9!#$&^_.+-]+/[A-Za-z0-9!#$&^_.+-]+\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MimeTypeRegex();

    /// <summary>
    /// Determines whether the MIME type has a valid format.
    /// </summary>
    /// <returns><see langword="true"/> if the value matches the MIME type pattern (type/subtype); otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => !string.IsNullOrWhiteSpace(Value) && MimeTypeRegex().IsMatch(Value);

    /// <summary>
    /// Gets the type part of the MIME type.
    /// </summary>
    /// <returns>The substring before the first <c>/</c>, or an empty string if there is no slash.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetTypePart()
    {
        int slashIndex = Value.IndexOf('/');
        return slashIndex >= 0 ? Value[..slashIndex] : string.Empty;
    }

    /// <summary>
    /// Gets the subtype part of the MIME type.
    /// </summary>
    /// <returns>The substring after the first <c>/</c>, or an empty string if there is no slash.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetSubtypePart()
    {
        int slashIndex = Value.IndexOf('/');
        return slashIndex >= 0 ? Value[(slashIndex + 1)..] : string.Empty;
    }

    /// <summary>
    /// Determines whether this instance equals the specified <paramref name="other"/> value.
    /// </summary>
    /// <param name="other">The value to compare with this instance.</param>
    /// <returns><see langword="true"/> if the values are equal; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Comparison is case-insensitive because MimeType is defined as case-insensitive by its specification.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(MimeType? other)
        => other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override int CompareValue(string other)
        => string.Compare(Value, other, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
        => obj is MimeType other && Equals(other);

    /// <inheritdoc />
    /// <remarks>Hash code is case-insensitive to match <see cref="Equals(MimeType?)"/>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
        => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determines whether two instances are equal using the same case-insensitive rules as <see cref="Equals(MimeType?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if both are <see langword="null"/> or represent the same value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(MimeType? left, MimeType? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Determines whether two instances are not equal using the same case-insensitive rules as <see cref="Equals(MimeType?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if the instances represent different values; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(MimeType? left, MimeType? right)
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
    public static bool TryCreate(string? value, [NotNullWhen(true)] out MimeType? result)
    {
        if (value is not null)
        {
            MimeType candidate = new(value);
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
