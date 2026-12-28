// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

namespace StrongOf.Json;

/// <summary>
/// Obsolete compatibility alias for <see cref="StrongStringJsonConverter{TStrong}"/>.
/// </summary>
/// <typeparam name="TStrong">Concrete strong string type.</typeparam>
/// <remarks>
/// This converter is functionally identical to <see cref="StrongStringJsonConverter{TStrong}"/>.
/// Prefer using <see cref="StrongStringJsonConverter{TStrong}"/> for new code.
/// </remarks>
[Obsolete("Use StrongStringJsonConverter<TStrong> instead.")]
public class StrongStringOffsetJsonConverter<TStrong> : StrongStringJsonConverter<TStrong>
    where TStrong : StrongString<TStrong>, IStrongOf<string, TStrong>;
