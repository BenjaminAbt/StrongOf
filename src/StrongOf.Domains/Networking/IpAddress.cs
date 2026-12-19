// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Networking;

/// <summary>
/// Represents a strongly-typed IP address (v4 or v6).
/// </summary>
/// <remarks>
/// <para>
/// This type wraps a string value representing an IP address.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// IpAddress ip = new("192.168.1.1");
/// bool isValid = ip.IsValidFormat();
/// bool isV4 = ip.IsIPv4();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<IpAddress>))]
[StrongString]
public sealed partial class IpAddress : IValidatable
{
    /// <summary>
    /// Validates whether the IP address has a valid format.
    /// </summary>
    /// <returns><c>true</c> if the IP address format is valid; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// IpAddress ip = new("192.168.1.1");
    /// bool isValid = ip.IsValidFormat(); // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => TryParseStrict(Value, out _);

    /// <summary>
    /// Determines whether the IP address is IPv4.
    /// </summary>
    /// <returns><c>true</c> if the IP address is IPv4; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// IpAddress ip = new("192.168.1.1");
    /// bool isV4 = ip.IsIPv4(); // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsIPv4()
        => TryParseStrict(Value, out IPAddress? ip) &&
           ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork;

    /// <summary>
    /// Determines whether the IP address is IPv6.
    /// </summary>
    /// <returns><c>true</c> if the IP address is IPv6; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// IpAddress ip = new("::1");
    /// bool isV6 = ip.IsIPv6(); // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsIPv6()
        => TryParseStrict(Value, out IPAddress? ip) &&
           ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6;

    /// <summary>
    /// Determines whether the IP address is a loopback address.
    /// </summary>
    /// <returns><c>true</c> if the IP address is a loopback address; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsLoopback()
        => TryParseStrict(Value, out IPAddress? ip) && IPAddress.IsLoopback(ip);

    /// <summary>
    /// Converts the IP address string to an <see cref="IPAddress"/> object.
    /// </summary>
    /// <returns>An <see cref="IPAddress"/> object, or <c>null</c> if the IP address is invalid.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IPAddress? ToIPAddress()
        => TryParseStrict(Value, out IPAddress? ip) ? ip : null;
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
    public static bool TryCreate(string? value, [NotNullWhen(true)] out IpAddress? result)
    {
        if (value is not null)
        {
            IpAddress candidate = new(value);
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
    /// Parses <paramref name="value"/> like <see cref="IPAddress.TryParse(string?, out IPAddress?)"/>, but accepts IPv4
    /// only in dotted-quad decimal form. The legacy forms <c>1</c>, <c>127.1</c> and octal <c>010.0.0.1</c>
    /// are rejected because they silently map to unexpected addresses.
    /// </summary>
    private static bool TryParseStrict(string value, [NotNullWhen(true)] out IPAddress? address)
    {
        if (!IPAddress.TryParse(value, out address))
        {
            return false;
        }

        if (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && !IsDottedQuad(value))
        {
            address = null;
            return false;
        }

        return true;
    }

    private static bool IsDottedQuad(ReadOnlySpan<char> value)
    {
        int parts = 0;
        foreach (Range range in value.Split('.'))
        {
            ReadOnlySpan<char> part = value[range];
            if (++parts > 4
                || part.Length is 0 or > 3
                || part.ContainsAnyExceptInRange('0', '9')
                || (part.Length > 1 && part[0] == '0'))
            {
                return false;
            }

            int octet = 0;
            foreach (char digit in part)
            {
                octet = (octet * 10) + (digit - '0');
            }

            if (octet > 255)
            {
                return false;
            }
        }

        return parts == 4;
    }
}
