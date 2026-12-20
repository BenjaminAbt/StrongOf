// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Finance;

/// <summary>
/// Represents a strongly-typed International Bank Account Number (IBAN).
/// </summary>
/// <remarks>
/// <para>
/// The IBAN format consists of a 2-letter country code, 2 check digits, and a BBAN (Basic Bank Account Number).
/// Maximum length is 34 characters.
/// </para>
/// <para>
/// <see cref="IsValidFormat"/> validates the structural format only. The mod-97 check digits can be
/// verified separately with <see cref="IsValidChecksum"/> where the application policy requires it.
/// Spaces are ignored and letters are compared case-insensitively by all members.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// Iban iban = new("DE89370400440532013000");
/// bool isValid = iban.IsValidFormat();
/// string country = iban.GetCountryCode();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<Iban>))]
[StrongString]
public sealed partial class Iban : IValidatable
{
    // Country code (2) + check digits (2) + BBAN (1-30).
    private const int MinLength = 5;
    private const int MaxLength = 34;

    /// <summary>
    /// Validates whether the IBAN has a valid structural format.
    /// </summary>
    /// <remarks>
    /// This checks the basic structure only (country code + check digits + alphanumeric BBAN), ignoring
    /// spaces and letter case. Use <see cref="IsValidChecksum"/> for the mod-97 check digit validation.
    /// </remarks>
    public bool IsValidFormat()
    {
        Span<char> buffer = stackalloc char[MaxLength];
        return TryNormalize(Value, buffer, out int length) && HasValidStructure(buffer[..length]);
    }

    /// <summary>
    /// Validates the structural format and the ISO 13616 mod-97 check digits.
    /// </summary>
    /// <returns><see langword="true"/> if the IBAN is structurally valid and its check digits are correct; otherwise, <see langword="false"/>.</returns>
    /// <example>
    /// <code>
    /// new Iban("DE89 3704 0044 0532 0130 00").IsValidChecksum(); // true
    /// new Iban("DE88 3704 0044 0532 0130 00").IsValidChecksum(); // false
    /// </code>
    /// </example>
    public bool IsValidChecksum()
    {
        Span<char> buffer = stackalloc char[MaxLength];
        if (!TryNormalize(Value, buffer, out int length))
        {
            return false;
        }

        ReadOnlySpan<char> iban = buffer[..length];
        if (!HasValidStructure(iban))
        {
            return false;
        }

        // Move the first four characters to the end and map letters to 10..35, reducing mod 97 on the fly.
        int remainder = 0;
        for (int i = 0; i < iban.Length; i++)
        {
            char c = iban[(i + 4) % iban.Length];
            remainder = char.IsAsciiDigit(c)
                ? ((remainder * 10) + (c - '0')) % 97
                : ((remainder * 100) + (c - 'A' + 10)) % 97;
        }

        return remainder == 1;
    }

    /// <summary>
    /// Gets the 2-letter country code from the IBAN.
    /// </summary>
    /// <returns>The upper-case country code (e.g., "DE"), or an empty string if the value is too short.</returns>
    public string GetCountryCode()
    {
        Span<char> buffer = stackalloc char[MaxLength];
        return TryNormalize(Value, buffer, out int length) && length >= 2
            ? new string(buffer[..2])
            : string.Empty;
    }

    /// <summary>
    /// Returns the upper-case IBAN with a space after every 4 characters for readability.
    /// </summary>
    /// <returns>The formatted IBAN, or the original value if it contains too many characters to be an IBAN.</returns>
    public string ToFormattedString()
    {
        Span<char> buffer = stackalloc char[MaxLength];
        if (!TryNormalize(Value, buffer, out int length))
        {
            return Value;
        }

        if (length == 0)
        {
            return string.Empty;
        }

        // 34 characters need at most 8 separators.
        Span<char> formatted = stackalloc char[MaxLength + ((MaxLength - 1) / 4)];
        int written = 0;
        for (int i = 0; i < length; i++)
        {
            if (i > 0 && i % 4 == 0)
            {
                formatted[written++] = ' ';
            }

            formatted[written++] = buffer[i];
        }

        return new string(formatted[..written]);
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
    public static bool TryCreate(string? value, [NotNullWhen(true)] out Iban? result)
    {
        if (value is not null)
        {
            Iban candidate = new(value);
            if (candidate.IsValidFormat())
            {
                result = candidate;
                return true;
            }
        }
        result = null;
        return false;
    }

    /// <summary>
    /// Copies <paramref name="value"/> into <paramref name="destination"/> without spaces and with ASCII letters upper-cased.
    /// </summary>
    /// <returns><see langword="false"/> if more than <see cref="MaxLength"/> non-space characters are present.</returns>
    private static bool TryNormalize(ReadOnlySpan<char> value, Span<char> destination, out int length)
    {
        length = 0;
        foreach (char c in value)
        {
            if (c == ' ')
            {
                continue;
            }

            if (length == destination.Length)
            {
                return false;
            }

            destination[length++] = char.IsAsciiLetterLower(c) ? (char)(c - ('a' - 'A')) : c;
        }

        return true;
    }

    private static bool HasValidStructure(ReadOnlySpan<char> iban)
        => iban.Length >= MinLength
            && char.IsAsciiLetterUpper(iban[0])
            && char.IsAsciiLetterUpper(iban[1])
            && char.IsAsciiDigit(iban[2])
            && char.IsAsciiDigit(iban[3])
            && !iban[4..].ContainsAnyExcept(s_bbanChars);

    private static readonly SearchValues<char> s_bbanChars =
        SearchValues.Create("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ");
}
