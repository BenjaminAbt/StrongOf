// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.People;

/// <summary>
/// Represents a strongly-typed age value.
/// </summary>
/// <remarks>
/// <para>
/// This type wraps an integer value representing a person's age in years.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// Age age = new(25);
/// bool isAdult = age.IsAdult();
/// </code>
/// </example>
[DebuggerDisplay("{Value} years")]
[TypeConverter(typeof(StrongInt32TypeConverter<Age>))]
[StrongInt32]
public sealed partial class Age : IValidatable
{
    /// <summary>
    /// The minimum valid age value.
    /// </summary>
    public const int MinValue = 0;

    /// <summary>
    /// The maximum valid age value.
    /// </summary>
    public const int MaxValue = 150;

    /// <summary>
    /// The default adult age threshold.
    /// </summary>
    public const int AdultAge = 18;

    /// <summary>
    /// Creates an <see cref="Age"/> from a birth date.
    /// </summary>
    /// <param name="birthDate">The birth date.</param>
    /// <returns>A new <see cref="Age"/> instance.</returns>
    /// <remarks>
    /// Age is calculated using calendar-year difference and then corrected when the birthday
    /// has not yet occurred in the current year.
    /// </remarks>
    /// <example>
    /// <code>
    /// DateTime birthDate = new(1990, 5, 15);
    /// Age age = Age.FromBirthDate(birthDate);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Age FromBirthDate(DateTime birthDate)
    {
        DateTime today = DateTime.Today;
        int age = today.Year - birthDate.Year;
        // If this year's birthday is still in the future, subtract one to avoid off-by-one age.
        if (birthDate.Date > today.AddYears(-age))
        {
            age--;
        }
        return new(age);
    }

    /// <summary>
    /// Validates whether the age is within the valid range (0-150).
    /// </summary>
    /// <returns><c>true</c> if the age is within valid range; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsValidRange();

    /// <inheritdoc cref="IsValidFormat"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidRange()
        => IsValidValue(Value);

    private static bool IsValidValue(int value)
        => value >= MinValue && value <= MaxValue;

    /// <summary>
    /// Determines whether the age represents an adult (18 years or older by default).
    /// </summary>
    /// <param name="adultAge">The age threshold for adulthood. Defaults to 18.</param>
    /// <returns><c>true</c> if the age is adult; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// Age age = new(21);
    /// bool isAdult = age.IsAdult(); // true
    /// bool isAdultIn21 = age.IsAdult(21); // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsAdult(int adultAge = AdultAge)
        => Value >= adultAge;

    /// <summary>
    /// Determines whether the age represents a minor (under 18 years by default).
    /// </summary>
    /// <param name="adultAge">The age threshold for adulthood. Defaults to 18.</param>
    /// <returns><c>true</c> if the age is a minor; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsMinor(int adultAge = AdultAge)
        => Value < adultAge;

    /// <summary>
    /// Tries to create a new instance if <paramref name="value"/> satisfies <see cref="IsValidFormat"/>.
    /// </summary>
    /// <param name="value">The value to validate and wrap.</param>
    /// <param name="result">
    /// When this method returns, contains the created instance if the value is valid;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the value passes <see cref="IsValidFormat"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryCreate(int value, [NotNullWhen(true)] out Age? result)
    {
        result = IsValidValue(value) ? new(value) : null;
        return result is not null;
    }
}
