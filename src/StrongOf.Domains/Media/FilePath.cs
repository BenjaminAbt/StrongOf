// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Media;

/// <summary>
/// Represents a strongly-typed file system path.
/// </summary>
/// <remarks>
/// <para>
/// Use <see cref="IsValidPath"/> to verify the value contains no invalid path characters.
/// Helper methods <see cref="GetExtension"/> and <see cref="GetFileName"/> delegate to <see cref="Path"/>.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// FilePath path = new("/var/data/file.json");
/// bool valid = path.IsValidPath(); // true
/// string ext  = path.GetExtension(); // ".json"
/// string name = path.GetFileName();  // "file.json"
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<FilePath>))]
[StrongString]
public sealed partial class FilePath : IValidatable
{
    // Path.GetInvalidPathChars() allocates a new array per call; build the lookup once.
    private static readonly SearchValues<char> s_invalidPathChars = SearchValues.Create(Path.GetInvalidPathChars());

    /// <summary>
    /// Validates whether the file path contains no invalid path characters.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if the value is non-empty and contains no characters from
    /// <see cref="Path.GetInvalidPathChars"/>; otherwise, <see langword="false"/>.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsValidPath();

    /// <summary>
    /// Determines whether the file path is valid (contains no invalid path characters).
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if the value is non-empty and contains no characters from
    /// <see cref="Path.GetInvalidPathChars"/>; otherwise, <see langword="false"/>.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidPath()
    {
        if (string.IsNullOrWhiteSpace(Value))
        {
            return false;
        }

        return !Value.AsSpan().ContainsAny(s_invalidPathChars);
    }

    /// <summary>
    /// Gets the file extension of the path.
    /// </summary>
    /// <returns>The extension including the leading dot (e.g. <c>".txt"</c>), or an empty string if there is no extension.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetExtension()
        => Path.GetExtension(Value);

    /// <summary>
    /// Gets the file name of the path.
    /// </summary>
    /// <returns>The file name including extension (e.g. <c>"file.txt"</c>).</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetFileName()
        => Path.GetFileName(Value);
}
