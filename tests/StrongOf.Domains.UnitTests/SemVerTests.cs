// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

namespace StrongOf.Domains.UnitTests;

/// <summary>
/// Tests for <see cref="SemVer"/>.
/// </summary>
public class SemVerTests
{
    [Fact]
    public void Constructor_WithValue_SetsValue()
    {
        SemVer version = new SemVer("1.2.3");
        Assert.Equal("1.2.3", version.Value);
    }

    [Theory]
    [InlineData("1.0.0", true)]
    [InlineData("1.2.3-alpha", true)]
    [InlineData("1.2.3+build", true)]
    [InlineData("0.0.0-0.01a.2+001", true)]
    [InlineData("1.2.3-00", false)]
    [InlineData("1.2.3-alpha.01+build", false)]
    [InlineData("1.2.3-01.beta", false)]
    [InlineData("1.2.3\n", false)]
    [InlineData("1.2.3\u0664", false)]
    [InlineData("2147483648.0.0", true)]
    [InlineData("01.2.3", false)]
    [InlineData("1.2", false)]
    public void IsValidFormat_ReturnsExpected(string value, bool expected)
    {
        SemVer version = new SemVer(value);
        Assert.Equal(expected, version.IsValidFormat());

        Assert.Equal(expected, SemVer.TryCreate(value, out SemVer? created));
        Assert.Equal(expected ? value : null, created?.Value);
    }

    [Theory]
    [InlineData("2.1.0", 2)]
    [InlineData("0.0.0", 0)]
    [InlineData("2147483647.1.0", int.MaxValue)]
    [InlineData("12", 12)]
    public void TryGetMajor_ReturnsExpected(string value, int expected)
    {
        SemVer version = new(value);
        Assert.True(version.TryGetMajor(out int major));
        Assert.Equal(expected, major);
    }

    [Theory]
    [InlineData("")]
    [InlineData(".2.3")]
    [InlineData("+1.2.3")]
    [InlineData("-1.2.3")]
    [InlineData("01.2.3")]
    [InlineData("1\0.2.3")]
    [InlineData("2147483648.0.0")]
    public void TryGetMajor_WithInvalid_ReturnsFalse(string value)
    {
        SemVer version = new(value);
        Assert.False(version.TryGetMajor(out int major));
        Assert.Equal(0, major);
    }

    [Fact]
    public void TypeConverter_ConvertFromString_ReturnsInstance()
    {
        StrongStringTypeConverter<SemVer> converter = new StrongStringTypeConverter<SemVer>();
        SemVer? result = converter.ConvertFrom("1.2.3") as SemVer;

        Assert.NotNull(result);
        Assert.Equal("1.2.3", result.Value);
    }

    [Fact]
    public void TypeConverter_CanConvertFromInt_ReturnsFalse()
    {
        StrongStringTypeConverter<SemVer> converter = new StrongStringTypeConverter<SemVer>();
        Assert.False(converter.CanConvertFrom(typeof(int)));
    }
}
