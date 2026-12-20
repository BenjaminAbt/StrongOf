// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace StrongOf.Domains.Media;

/// <summary>
/// Represents a strongly-typed file extension (e.g. <c>.txt</c>, <c>.json</c>).
/// </summary>
/// <remarks>
/// <para>
/// A valid extension starts with a dot followed by 1–10 alphanumeric characters.
/// Equality and hash code comparisons are case-insensitive.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// FileExtension ext = new(".json");
/// bool valid   = ext.IsValidFormat(); // true
/// string noDot = ext.WithoutDot();   // "json"
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<FileExtension>))]
[StrongString]
public sealed partial class FileExtension : IValidatable, IEquatable<FileExtension>
{
    [GeneratedRegex(@"\A\.[A-Za-z0-9]{1,10}\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FileExtensionRegex();

    /// <summary>
    /// Determines whether the file extension has a valid format.
    /// </summary>
    /// <returns><see langword="true"/> if the value matches <c>^\.[A-Za-z0-9]{1,10}$</c>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => !string.IsNullOrWhiteSpace(Value) && FileExtensionRegex().IsMatch(Value);

    /// <summary>
    /// Returns the extension without the leading dot.
    /// </summary>
    /// <returns>The value without the leading <c>.</c>, or the original value if it does not start with a dot.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string WithoutDot()
        => Value.StartsWith(".", StringComparison.Ordinal) ? Value[1..] : Value;

    /// <summary>
    /// Determines whether this instance equals the specified <paramref name="other"/> value.
    /// </summary>
    /// <param name="other">The value to compare with this instance.</param>
    /// <returns><see langword="true"/> if the values are equal; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Comparison is case-insensitive because FileExtension is defined as case-insensitive by its specification.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(FileExtension? other)
        => other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override int CompareValue(string other)
        => string.Compare(Value, other, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
        => obj is FileExtension other && Equals(other);

    /// <inheritdoc />
    /// <remarks>Hash code is case-insensitive to match <see cref="Equals(FileExtension?)"/>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
        => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determines whether two instances are equal using the same case-insensitive rules as <see cref="Equals(FileExtension?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if both are <see langword="null"/> or represent the same value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FileExtension? left, FileExtension? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Determines whether two instances are not equal using the same case-insensitive rules as <see cref="Equals(FileExtension?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if the instances represent different values; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FileExtension? left, FileExtension? right)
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
    public static bool TryCreate(string? value, [NotNullWhen(true)] out FileExtension? result)
    {
        if (value is not null)
        {
            FileExtension candidate = new(value);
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
