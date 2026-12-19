// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.People;

/// <summary>
/// Represents a strongly-typed middle name.
/// </summary>
/// <remarks>
/// <para>
/// The middle name must be between <see cref="MinLength"/> and <see cref="MaxLength"/> characters (1–50).
/// </para>
/// </remarks>
/// <example>
/// <code>
/// MiddleName name = new("James");
/// bool valid = name.IsValidLength(); // true
/// string trimmed = name.Trimmed();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<MiddleName>))]
[StrongString]
public sealed partial class MiddleName : IValidatable
{
    /// <summary>
    /// Minimum length for a valid middle name.
    /// </summary>
    public const int MinLength = 1;

    /// <summary>
    /// Maximum length for a valid middle name.
    /// </summary>
    public const int MaxLength = 50;

    /// <summary>
    /// Validates whether the middle name has a valid length.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if the value is non-empty and between
    /// <see cref="MinLength"/> and <see cref="MaxLength"/> characters inclusive;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsValidLength();

    /// <inheritdoc cref="IsValidFormat"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidLength()
        => !string.IsNullOrWhiteSpace(Value) && Value.Length >= MinLength && Value.Length <= MaxLength;

    /// <summary>
    /// Returns the trimmed middle name.
    /// </summary>
    /// <returns>The <see cref="P:StrongOf.StrongOf{System.String,MiddleName}.Value"/> with leading and trailing white-space removed.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string Trimmed()
        => Value.Trim();

    /// <summary>
    /// Tries to create a new instance if <paramref name="value"/> satisfies <see cref="IsValidFormat"/>.
    /// </summary>
    /// <param name="value">The value to validate and wrap.</param>
    /// <param name="result">
    /// When this method returns, contains the created instance if the value is valid;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the value is non-null and passes <see cref="IsValidFormat"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryCreate(string? value, [NotNullWhen(true)] out MiddleName? result)
    {
        if (value is null)
        {
            result = null;
            return false;
        }

        MiddleName candidate = new(value);
        result = candidate.IsValidFormat() ? candidate : null;
        return result is not null;
    }
}
