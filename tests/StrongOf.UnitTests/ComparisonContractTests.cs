// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using StrongOf.UnitTests.Generated;
using Xunit;

namespace StrongOf.UnitTests;

public sealed class ComparisonContractTests
{
    private readonly record struct Comparison(bool Equal, bool Unequal, bool Less, bool Greater, bool LessOrEqual, bool GreaterOrEqual);

    private static readonly Comparison s_equal = new(true, false, false, false, true, true);
    private static readonly Comparison s_less = new(false, true, true, false, true, false);
    private static readonly Comparison s_greater = new(false, true, false, true, false, true);
    private static readonly Comparison s_unordered = new(false, true, false, false, false, false);

    // Keep both operand types concrete at the call site so C# selects the actual operator overload.
    [Fact]
    public void SameTypeOperatorsRespectEqualityOrderingAndNulls()
    {
        CheckStrong(new GenQuantity(1), new GenQuantity(2),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckStrong(new GenFileSize(1L), new GenFileSize(2L),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckStrong(new GenAmount(1m), new GenAmount(2m),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckStrong(new GenRatio(1d), new GenRatio(2d),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckStrong(new GenGrade('A'), new GenGrade('B'),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckStrong(new GenCreatedAt(DateTime.UnixEpoch), new GenCreatedAt(DateTime.UnixEpoch.AddTicks(1)),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckStrong(new GenOccurredAt(DateTimeOffset.UnixEpoch), new GenOccurredAt(DateTimeOffset.UnixEpoch.AddTicks(1)),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckStrong(new GenUserId(Guid.Empty), new GenUserId(Guid.AllBitsSet),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckStrong(new GenTimeout(TimeSpan.Zero), new GenTimeout(TimeSpan.FromTicks(1)),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b), nullSortsFirst: true);
        CheckStrong(new GenAlias("a"), new GenAlias("b"),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckStrong(new GenIsActive(false), new GenIsActive(true),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
    }

    private static void CheckStrong<T>(T low, T high, Func<T?, T?, Comparison> compare, bool nullSortsFirst = false)
        where T : class
    {
        Assert.Equal(s_equal, compare(low, low));
        Assert.Equal(s_less, compare(low, high));
        Assert.Equal(s_greater, compare(high, low));
        Assert.Equal(s_equal, compare(null, null));
        Assert.Equal(nullSortsFirst ? s_less : s_unordered, compare(null, low));
        Assert.Equal(nullSortsFirst ? s_greater : s_unordered, compare(low, null));
    }

    [Fact]
    public void PrimitiveOperatorsAcceptEqualValuesAndHandleMissingWrappers()
    {
        CheckPrimitive(new GenQuantity(1), 1, 2,
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckPrimitive(new GenFileSize(1L), 1L, 2L,
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckPrimitive(new GenAmount(1m), 1m, 2m,
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckPrimitive(new GenRatio(1d), 1d, 2d,
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckPrimitive(new GenGrade('A'), 'A', 'B',
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckPrimitive(new GenCreatedAt(DateTime.UnixEpoch), DateTime.UnixEpoch, DateTime.UnixEpoch.AddTicks(1),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckPrimitive(new GenOccurredAt(DateTimeOffset.UnixEpoch), DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch.AddTicks(1),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckPrimitive(new GenUserId(Guid.Empty), Guid.Empty, Guid.AllBitsSet,
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckPrimitive(new GenTimeout(TimeSpan.Zero), TimeSpan.Zero, TimeSpan.FromTicks(1),
            static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        GenIsActive? missing = null;
        Assert.False(missing == true);
        Assert.True(missing != true);
        Assert.True(new GenIsActive(true) == true);
        Assert.False(new GenIsActive(true) != true);
    }

    private static void CheckPrimitive<T, TValue>(T low, TValue same, TValue high, Func<T?, TValue, Comparison> compare)
        where T : class
    {
        Assert.Equal(s_equal, compare(low, same));
        Assert.Equal(s_less, compare(low, high));
        Assert.Equal(s_unordered, compare(null, same));
    }

    [Fact]
    public void BoxedOperandsPreserveNullSemantics()
    {
        CheckBoxed<GenQuantity>(static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckBoxed<GenFileSize>(static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckBoxed<GenAmount>(static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckBoxed<GenRatio>(static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckBoxed<GenGrade>(static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckBoxed<GenCreatedAt>(static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckBoxed<GenOccurredAt>(static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        CheckBoxed<GenUserId>(static (a, b) => new(a == b, a != b, a < b, a > b, a <= b, a >= b));
        GenGrade? grade = null;
        GenIsActive? active = null;
        Assert.True(grade == (object?)null);
        Assert.True(active == (object?)null);
        Assert.True(new GenGrade('A') == (object)'A');
        Assert.True(new GenGrade('A') == (object)new GenGrade('A'));
        Assert.True(new GenGrade('A') != new object());
        Assert.True(new GenIsActive(true) == (object)true);
        Assert.True(new GenIsActive(true) == (object)new GenIsActive(true));
        Assert.True(new GenIsActive(true) != new object());
        Assert.True(new GenOccurredAt(DateTimeOffset.UnixEpoch) == (object)DateTime.UnixEpoch);
        Assert.True(new GenAmount(1m) == (object)1U);
    }

    private static void CheckBoxed<T>(Func<T?, object?, Comparison> compare)
        where T : class
    {
        Assert.Equal(s_equal, compare(null, null));
        Assert.Equal(s_unordered, compare(null, new object()));
    }
}
