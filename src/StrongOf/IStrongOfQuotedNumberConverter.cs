// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

namespace StrongOf;

/// <summary>
/// Marks a converter that writes a numeric strong type as a JSON string.
/// Schema generators can discover the wire type without depending on the JSON adapter.
/// </summary>
public interface IStrongOfQuotedNumberConverter;
