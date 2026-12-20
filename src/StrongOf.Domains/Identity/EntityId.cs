// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Identity;

/// <summary>
/// Represents a strongly-typed generic entity identifier (GUID-based).
/// </summary>
/// <remarks>
/// <para>
/// This type wraps a GUID value representing a unique entity identifier.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// EntityId entityId = new(Guid.NewGuid());
/// bool isEmpty = entityId.IsEmpty();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongGuidTypeConverter<EntityId>))]
[StrongGuid]
public sealed partial class EntityId
{
    /// <summary>
    /// Gets an empty <see cref="EntityId"/>.
    /// </summary>
    public static new EntityId Empty => StrongGuid<EntityId>.Empty();

    /// <summary>
    /// Determines whether the entity ID has a value (not empty).
    /// </summary>
    /// <returns><c>true</c> if the entity ID has a value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasValue()
        => Value != Guid.Empty;

    /// <summary>
    /// Gets the entity ID as a short string representation (first 8 characters).
    /// </summary>
    /// <returns>The short string representation.</returns>
    /// <example>
    /// <code>
    /// EntityId entityId = new(Guid.Parse("12345678-1234-1234-1234-123456789012"));
    /// string shortId = entityId.ToShortString(); // "12345678"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string ToShortString()
    {
        // Format into a stack buffer so only the 8-character result is allocated.
        Span<char> buffer = stackalloc char[32];
        Value.TryFormat(buffer, out _, "N");
        return new string(buffer[..8]);
    }
}
