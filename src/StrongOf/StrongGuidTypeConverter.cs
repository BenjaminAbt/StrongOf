// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Globalization;

namespace StrongOf;

/// <summary>
/// A reusable <see cref="TypeConverter"/> for any <see cref="StrongGuid{TStrong}"/> type.
/// Supports conversion from <see cref="Guid"/> and <see cref="string"/>.
/// </summary>
/// <typeparam name="TStrong">The concrete strong-guid type.</typeparam>
public class StrongGuidTypeConverter<TStrong> : TypeConverter
    where TStrong : StrongGuid<TStrong>, IStrongOf<Guid, TStrong>
{
    /// <inheritdoc />
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(Guid) || sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc />
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        => value switch
        {
            Guid g => StrongOf<Guid, TStrong>.From(g),
            string s when Guid.TryParse(s, out Guid parsed) => StrongOf<Guid, TStrong>.From(parsed),
            _ => base.ConvertFrom(context, culture, value)
        };

    /// <inheritdoc />
    /// <remarks>Supports conversion to <see cref="Guid"/> and to <see cref="string"/> (invariant culture when <c>culture</c> is <c>null</c>).</remarks>
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
        => destinationType == typeof(Guid) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    /// <inheritdoc />
    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
    {
        if (value is TStrong strong)
        {
            if (destinationType == typeof(Guid))
            {
                return strong.Value;
            }

            if (destinationType == typeof(string))
            {
                return strong.Value.ToString();
            }
        }

        return base.ConvertTo(context, culture, value, destinationType);
    }
}
