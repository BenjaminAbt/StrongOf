// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.People;

/// <summary>
/// Represents a strongly-typed full name combining first and last name.
/// </summary>
/// <remarks>
/// <para>
/// This type wraps a string value representing a person's full name.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// FullName fullName = new("John Smith");
/// string value = fullName.Value;
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<FullName>))]
[StrongString]
public sealed partial class FullName : IValidatable
{
    /// <summary>
    /// Creates a <see cref="FullName"/> from a <see cref="FirstName"/> and <see cref="LastName"/>.
    /// </summary>
    /// <param name="firstName">The first name.</param>
    /// <param name="lastName">The last name.</param>
    /// <returns>A new <see cref="FullName"/> instance.</returns>
    /// <remarks>
    /// This factory enforces a canonical "First Last" representation with exactly one
    /// separator space between both name components.
    /// </remarks>
    /// <example>
    /// <code>
    /// FirstName firstName = new("John");
    /// LastName lastName = new("Smith");
    /// FullName fullName = FullName.FromNames(firstName, lastName); // "John Smith"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FullName FromNames(FirstName firstName, LastName lastName)
        => new($"{firstName.Value} {lastName.Value}");

    /// <summary>
    /// Checks for at least two space-separated parts, ignoring surrounding whitespace.
    /// </summary>
    /// <returns><c>true</c> if the full name format is valid; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => HasMultipleParts(Value);

    private static bool HasMultipleParts(string value)
        => value.AsSpan().Trim().Contains(' ');

    /// <summary>
    /// Gets the first part of the full name (typically the first name).
    /// </summary>
    /// <returns>The first space-separated part, ignoring surrounding whitespace.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetFirstPart()
    {
        ReadOnlySpan<char> name = Value.AsSpan().Trim();
        int spaceIndex = name.IndexOf(' ');
        return spaceIndex >= 0 ? name[..spaceIndex].ToString() : Value.Trim();
    }

    /// <summary>
    /// Gets the last part of the full name (typically the last name).
    /// </summary>
    /// <returns>The last space-separated part, ignoring surrounding whitespace.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetLastPart()
    {
        ReadOnlySpan<char> name = Value.AsSpan().Trim();
        int spaceIndex = name.LastIndexOf(' ');
        return spaceIndex >= 0 ? name[(spaceIndex + 1)..].ToString() : Value.Trim();
    }

    /// <summary>
    /// Gets the initials from the full name.
    /// </summary>
    /// <returns>The initials (first letter of each word).</returns>
    /// <example>
    /// <code>
    /// FullName fullName = new("John Michael Smith");
    /// string initials = fullName.GetInitials(); // "JMS"
    /// </code>
    /// </example>
    public string GetInitials()
    {
        ReadOnlySpan<char> name = Value.AsSpan().Trim();
        if (name.IsEmpty)
        {
            return string.Empty;
        }

        // Count word starts so only the final string needs to be allocated.
        int count = 1;
        for (int i = 1; i < name.Length; i++)
        {
            if (name[i - 1] == ' ' && name[i] != ' ')
            {
                count++;
            }
        }

        return string.Create(count, name, WriteInitials);

        static void WriteInitials(Span<char> initials, ReadOnlySpan<char> source)
        {
            initials[0] = char.ToUpperInvariant(source[0]);
            int index = 1;
            for (int i = 1; i < source.Length; i++)
            {
                if (source[i - 1] == ' ' && source[i] != ' ')
                {
                    initials[index++] = char.ToUpperInvariant(source[i]);
                }
            }
        }
    }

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
    public static bool TryCreate(string? value, [NotNullWhen(true)] out FullName? result)
    {
        result = value is not null && HasMultipleParts(value) ? new(value) : null;
        return result is not null;
    }
}
