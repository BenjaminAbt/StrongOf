// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Networking;

/// <summary>
/// Represents a strongly-typed network port number.
/// </summary>
/// <remarks>
/// <para>
/// This type wraps an integer value representing a network port (0-65535).
/// </para>
/// </remarks>
/// <example>
/// <code>
/// Port port = new(443);
/// bool isWellKnown = port.IsWellKnownPort();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongInt32TypeConverter<Port>))]
[StrongInt32]
public sealed partial class Port : IValidatable
{
    /// <summary>
    /// The minimum valid port number.
    /// </summary>
    public const int MinValue = 0;

    /// <summary>
    /// The maximum valid port number.
    /// </summary>
    public const int MaxValue = 65535;

    /// <summary>
    /// The upper bound for well-known ports (0-1023).
    /// </summary>
    public const int WellKnownPortMax = 1023;

    /// <summary>
    /// The upper bound for registered ports (1024-49151).
    /// </summary>
    public const int RegisteredPortMax = 49151;

    /// <summary>
    /// Common HTTP port.
    /// </summary>
    public static Port Http { get; } = new(80);

    /// <summary>
    /// Common HTTPS port.
    /// </summary>
    public static Port Https { get; } = new(443);

    /// <summary>
    /// Common SSH port.
    /// </summary>
    public static Port Ssh { get; } = new(22);

    /// <summary>
    /// Common FTP port.
    /// </summary>
    public static Port Ftp { get; } = new(21);

    /// <summary>
    /// Validates whether the port number is within the valid range (0-65535).
    /// </summary>
    /// <returns><c>true</c> if the port is within valid range; otherwise, <c>false</c>.</returns>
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
    /// Determines whether the port is a well-known port (0-1023).
    /// </summary>
    /// <returns><c>true</c> if the port is a well-known port; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// Port port = new(80);
    /// bool isWellKnown = port.IsWellKnownPort(); // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsWellKnownPort()
        => Value >= MinValue && Value <= WellKnownPortMax;

    /// <summary>
    /// Determines whether the port is a registered port (1024-49151).
    /// </summary>
    /// <returns><c>true</c> if the port is a registered port; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsRegisteredPort()
        => Value > WellKnownPortMax && Value <= RegisteredPortMax;

    /// <summary>
    /// Determines whether the port is a dynamic/private port (49152-65535).
    /// </summary>
    /// <returns><c>true</c> if the port is a dynamic port; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsDynamicPort()
        => Value > RegisteredPortMax && Value <= MaxValue;

    /// <summary>
    /// Tries to create a new instance if <paramref name="value"/> satisfies <see cref="IsValidFormat"/>.
    /// </summary>
    /// <param name="value">The value to validate and wrap.</param>
    /// <param name="result">
    /// When this method returns, contains the created instance if the value is valid;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the value passes <see cref="IsValidFormat"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryCreate(int value, [NotNullWhen(true)] out Port? result)
    {
        result = IsValidValue(value) ? new(value) : null;
        return result is not null;
    }
}
