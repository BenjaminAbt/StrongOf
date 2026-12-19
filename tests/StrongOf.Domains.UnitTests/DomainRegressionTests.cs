// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Globalization;

namespace StrongOf.Domains.UnitTests;

/// <summary>
/// Regression tests for validation, equality and formatting defects in the domain types.
/// </summary>
public sealed class DomainRegressionTests
{
    // Case-insensitive equality must be consistent across Equals, IEquatable<T>, == and hashing.

    [Fact]
    public void CaseInsensitiveTypes_DeduplicateInHashSet()
    {
        Assert.Single(new HashSet<HostName> { new("Example.com"), new("example.COM") });
        Assert.Single(new HashSet<CurrencyCode> { new("EUR"), new("eur") });
        Assert.Single(new HashSet<CountryCode> { new("DE"), new("de") });
        Assert.Single(new HashSet<LanguageCode> { new("en"), new("EN") });
        Assert.Single(new HashSet<Locale> { new("en-US"), new("EN-us") });
        Assert.Single(new HashSet<FileExtension> { new(".PDF"), new(".pdf") });
        Assert.Single(new HashSet<MimeType> { new("Text/Plain"), new("text/plain") });
        Assert.Single(new HashSet<MacAddress> { new("AA:BB:CC:DD:EE:FF"), new("aa:bb:cc:dd:ee:ff") });
    }

    [Fact]
    public void EquivalentValuesSortTogetherAcrossTypedAndBaseViews()
    {
        CheckEquivalent(new CurrencyCode("EUR"), new CurrencyCode("eur"));
        CheckEquivalent(new HostName("Example.com"), new HostName("example.COM"));
        CheckEquivalent(new CountryCode("DE"), new CountryCode("de"));
        CheckEquivalent(new LanguageCode("en"), new LanguageCode("EN"));
        CheckEquivalent(new Locale("en-US"), new Locale("EN-us"));
        CheckEquivalent(new FileExtension(".PDF"), new FileExtension(".pdf"));
        CheckEquivalent(new MimeType("Text/Plain"), new MimeType("text/plain"));
        CheckEquivalent(new MacAddress("AA:BB:CC:DD:EE:FF"), new MacAddress("aabbccddeeff"));
    }

    private static void CheckEquivalent<T>(T first, T second)
        where T : StrongString<T>, IStrongOf<string, T>
    {
        Assert.Single(new SortedSet<T> { first, second });
        Assert.Equal(0, first.CompareTo(second));
        Assert.Equal(0, first.CompareTo((object)second));
        Assert.True(first.Equals(second));
        Assert.True(first == second);
        Assert.True(first == (object)second);
        Assert.False(first < second);
        Assert.False(first > second);
        Assert.True(first <= second);
        Assert.True(first >= second);
        StrongOf<string, T> left = first;
        StrongOf<string, T> right = second;
        Assert.True(left == right);
        Assert.True(left == (object)right);
        Assert.True(left.Equals(right));
        Assert.False(left.Equals((StrongOf<string, T>?)null));
        Assert.Single(new HashSet<StrongOf<string, T>> { left, right });
    }

    [Fact]
    public void NullValuesRemainDistinctFromDomainValues()
    {
        Assert.True((CurrencyCode?)null == null);
        Assert.True((CountryCode?)null == null);
        Assert.True((LanguageCode?)null == null);
        Assert.True((Locale?)null == null);
        Assert.True((FileExtension?)null == null);
        Assert.True((MimeType?)null == null);
        Assert.True((MacAddress?)null == null);
        Assert.True(new LanguageCode("en") != null);
        Assert.True(new Locale("en-US") != null);
        Assert.True(new FileExtension(".pdf") != null);
        Assert.True(new MimeType("text/plain") != null);
    }

    [Fact]
    public void CaseInsensitiveTypes_EqualityOperatorsMatchEquals()
    {
        HostName upper = new("A.com");
        HostName lower = new("a.com");
        HostName? missing = null;

        Assert.True(upper == lower);
        Assert.False(upper != lower);
        Assert.True(EqualityComparer<HostName>.Default.Equals(upper, lower));
        Assert.False(upper == missing);
        Assert.True(missing == null);
    }

    // Regex anchors must not accept a trailing newline.

    [Theory]
    [InlineData("a@b.com\n")]
    [InlineData("a@b.com\r\n")]
    public void EmailAddress_RejectsTrailingNewline(string value)
        => Assert.False(EmailAddress.TryCreate(value, out _));

    [Fact]
    public void AnchoredPatterns_RejectTrailingNewline()
    {
        Assert.False(new Username("bob\n").IsValidFormat());
        Assert.False(new Slug("abc\n").IsValidFormat());
        Assert.False(new Sku("ABC-1\n").IsValidFormat());
        Assert.False(new ColorHex("#FFFFFF\n").IsValidFormat());
        Assert.False(new HouseNumber("12\n").IsValidFormat());
        Assert.False(new PhoneNumber("+49 30 1234567\n").IsValidFormat());
    }

    [Fact]
    public void HostName_RejectsHyphenAtLabelBoundaries()
    {
        Assert.False(new HostName("example.-com").IsValidFormat());
        Assert.False(new HostName("example.com-").IsValidFormat());
        Assert.True(new HostName("my-host.example.com").IsValidFormat());
    }

    [Theory]
    [InlineData("123456789|", false)]
    [InlineData("1|2|3|4|5|6|7|8|9|X", false)]
    [InlineData("٠٣٠٦٤٠٦١٥٢", false)]
    [InlineData("0-8044-2957-X", true)]
    [InlineData("0-8044-2957-x", true)]
    [InlineData("978-0-306-40615-7", true)]
    public void Isbn_ValidatesSeparatorsAndDigits(string value, bool expected)
        => Assert.Equal(expected, new Isbn(value).IsValidFormat());

    [Fact]
    public void Isbn_ToNormalizedString_RemovesSeparators()
    {
        Assert.Equal("9780306406157", new Isbn("978-0 306-40615-7").ToNormalizedString());
        Assert.Equal("9780306406157", new Isbn("9780306406157").ToNormalizedString());
    }

    [Fact]
    public void MacAddress_RequiresConsistentSeparators()
    {
        Assert.False(new MacAddress("00:11-22:33-44:55").IsValidFormat());
        Assert.True(new MacAddress("00:11:22:33:44:55").IsValidFormat());
        Assert.True(new MacAddress("00-11-22-33-44-55").IsValidFormat());
        Assert.True(new MacAddress("001122334455").IsValidFormat());
    }

    // IBAN

    [Fact]
    public void Iban_MembersIgnoreSpacesAndCase()
    {
        Iban iban = new(" de89 3704 0044 0532 0130 00");

        Assert.True(iban.IsValidFormat());
        Assert.Equal("DE", iban.GetCountryCode());
        Assert.Equal("DE89 3704 0044 0532 0130 00", iban.ToFormattedString());
    }

    [Theory]
    [InlineData("DE89 3704 0044 0532 0130 00", true)]
    [InlineData("GB29NWBK60161331926819", true)]
    [InlineData("gb29nwbk60161331926819", true)]
    [InlineData("DE88 3704 0044 0532 0130 00", false)]
    [InlineData("NOTANIBAN", false)]
    [InlineData("", false)]
    public void Iban_IsValidChecksum(string value, bool expected)
        => Assert.Equal(expected, new Iban(value).IsValidChecksum());

    [Fact]
    public void Iban_TooLong_IsInvalidAndFormatsUnchanged()
    {
        string value = new('1', 40);
        Iban iban = new(value);

        Assert.False(iban.IsValidFormat());
        Assert.Equal(value, iban.ToFormattedString());
    }

    // Numeric parsing must not throw for values that pass validation.

    [Theory]
    [InlineData("12A", 12)]
    [InlineData("12/3", 12)]
    [InlineData("99999999999", 0)]
    [InlineData("A1", 0)]
    public void HouseNumber_GetNumericPart_DoesNotThrow(string value, int expected)
        => Assert.Equal(expected, new HouseNumber(value).GetNumericPart());

    [Fact]
    public void HouseNumber_RejectsNonAsciiDigits()
        => Assert.False(new HouseNumber("١٢").IsValidFormat());

    // ASCII-only codes

    [Fact]
    public void Codes_RejectNonAsciiLetters()
    {
        Assert.False(new CountryCode("ÄÖ").IsValidFormat());
        Assert.False(new CurrencyCode("ÄÖÜ").IsValidFormat());
        Assert.False(new ZipCode("١٢٣٤٥").IsValidUsFormat());
        Assert.True(new ZipCode("12345-6789").IsValidUsFormat());
    }

    // Culture and caching

    [Fact]
    public void GeoCoordinate_ToString_IsCultureInvariant()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            Assert.Equal("52.52,13.405", GeoCoordinate.From(52.52m, 13.405m).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void GeoCoordinate_DistanceTo_NullThrows()
        => Assert.Throws<ArgumentNullException>(() => GeoCoordinate.From(0m, 0m).DistanceTo(null!));

    [Fact]
    public void GeoCoordinate_DistanceTo_AntipodalPointsIsFinite()
    {
        double distance = GeoCoordinate.From(0m, 0m).DistanceTo(GeoCoordinate.From(0m, 180m));

        Assert.True(double.IsFinite(distance));
    }

    [Fact]
    public void WellKnownInstances_AreCached()
    {
        Assert.Same(Port.Http, Port.Http);
        Assert.Same(Quantity.Zero, Quantity.Zero);
        Assert.Same(EntityId.Empty, EntityId.Empty);
    }

    [Fact]
    public void TimeZoneId_UnknownId_ReturnsFalse()
    {
        Assert.False(new TimeZoneId("Not/AZone").TryGetTimeZone(out TimeZoneInfo? timeZone));
        Assert.Null(timeZone);
        Assert.True(new TimeZoneId("UTC").TryGetTimeZone(out timeZone));
        Assert.NotNull(timeZone);
    }

    // MAC addresses are equal by canonical hex digits, regardless of separator or case.

    [Theory]
    [InlineData("00:1A:2B:3C:4D:5E", "00-1a-2b-3c-4d-5e")]
    [InlineData("00:1A:2B:3C:4D:5E", "001A2B3C4D5E")]
    public void MacAddress_EqualAcrossSeparators(string left, string right)
    {
        MacAddress a = new(left);
        MacAddress b = new(right);

        Assert.True(a == b);
        Assert.True(a.Equals(b));
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.Single(new HashSet<MacAddress> { a, b });
    }

    [Fact]
    public void MacAddress_NormalizesToColonFormat()
    {
        Assert.Equal("00:1A:2B:3C:4D:5E", new MacAddress("00-1a-2b-3c-4d-5e").GetNormalized());
        Assert.Equal("001A2B3C4D5E", new MacAddress("00:1a:2b:3c:4d:5e").GetWithoutSeparators());
        Assert.NotEqual(new MacAddress("00:1A:2B:3C:4D:5E"), new MacAddress("00:1A:2B:3C:4D:5F"));
    }

    [Theory]
    [InlineData("+1-555-123-4567", "+15551234567")]
    [InlineData("(555) 123 4567", "5551234567")]
    [InlineData("0049 30.1234", "0049301234")]
    [InlineData("   ", "")]
    public void PhoneNumber_GetNormalized_KeepsLeadingPlusAndDigits(string input, string expected)
        => Assert.Equal(expected, new PhoneNumber(input).GetNormalized());

    // Names accept typographic apostrophes and decomposed accents.

    [Theory]
    [InlineData("O\u2019Brien")]
    [InlineData("O'Brien")]
    [InlineData("Jose\u0301")]
    [InlineData("Mary-Jane")]
    public void Names_AcceptApostrophesAndCombiningMarks(string name)
    {
        Assert.True(new FirstName(name).IsValidFormat());
        Assert.True(new LastName(name).IsValidFormat());
        Assert.True(new City(name).IsValidFormat());
    }

    [Theory]
    [InlineData("Anna1")]
    [InlineData("   ")]
    [InlineData("Anna_Maria")]
    public void Names_RejectInvalidCharacters(string name)
    {
        Assert.False(new FirstName(name).IsValidFormat());
        Assert.False(new LastName(name).IsValidFormat());
        Assert.False(new City(name).IsValidFormat());
    }

    [Fact]
    public void Names_ToTitleCase()
    {
        Assert.Equal("John", new FirstName("jOHN").ToTitleCase());
        Assert.Equal("Smith", new LastName("SMITH").ToTitleCase());
    }

    // IPv4 accepts only dotted-quad decimal notation.

    [Theory]
    [InlineData("1")]
    [InlineData("127.1")]
    [InlineData("010.0.0.1")]
    [InlineData("256.0.0.1")]
    [InlineData("1.2.3.4.5")]
    [InlineData("1..2.3")]
    public void IpAddress_RejectsLegacyIPv4Forms(string value)
    {
        IpAddress ip = new(value);

        Assert.False(ip.IsValidFormat());
        Assert.False(ip.IsIPv4());
        Assert.Null(ip.ToIPAddress());
        Assert.False(IpAddress.TryCreate(value, out _));
    }

    [Theory]
    [InlineData("0.0.0.0")]
    [InlineData("127.0.0.1")]
    [InlineData("255.255.255.255")]
    public void IpAddress_AcceptsDottedQuad(string value)
    {
        IpAddress ip = new(value);

        Assert.True(ip.IsValidFormat());
        Assert.True(ip.IsIPv4());
    }

    [Fact]
    public void IpAddress_AcceptsIPv6()
    {
        IpAddress ip = new("::1");

        Assert.True(ip.IsIPv6());
        Assert.True(ip.IsLoopback());
    }

    // Url caches its parsed Uri; all accessors stay consistent.

    [Fact]
    public void Url_AccessorsAreConsistent()
    {
        Url url = new("https://example.com/path");

        Assert.True(url.IsValidFormat());
        Assert.Same(url.ToUri(), url.ToUri());
        Assert.Equal("example.com", url.GetHost());
        Assert.Equal("https", url.GetScheme());
        Assert.Equal("/path", url.GetPath());

        Url invalid = new("not a url");
        Assert.False(invalid.IsValidFormat());
        Assert.False(invalid.IsAbsoluteUri());
        Assert.Null(invalid.ToUri());
        Assert.Equal(string.Empty, invalid.GetHost());
    }

    [Fact]
    public void EntityId_ToShortString_ReturnsFirstEightHexDigits()
    {
        Guid guid = Guid.Parse("0123abcd-4567-89ab-cdef-0123456789ab");

        Assert.Equal("0123abcd", new EntityId(guid).ToShortString());
    }

    [Fact]
    public void HttpMethod_IsStandardMethodIgnoresCase()
    {
        Assert.True(new StrongOf.Domains.Networking.HttpMethod("get").IsStandard());
        Assert.False(new StrongOf.Domains.Networking.HttpMethod("BREW").IsStandard());
    }

    // TryCreate validates the same constraint as IsValidFormat.

    [Fact]
    public void TryCreate_ValidatesRange()
    {
        Assert.True(Port.TryCreate(443, out Port? port));
        Assert.Equal(443, port.Value);
        Assert.False(Port.TryCreate(70000, out Port? invalidPort));
        Assert.Null(invalidPort);

        Assert.True(Percentage.TryCreate(50m, out _));
        Assert.False(Percentage.TryCreate(101m, out _));
        Assert.True(Latitude.TryCreate(45m, out _));
        Assert.False(Latitude.TryCreate(91m, out _));
        Assert.True(Longitude.TryCreate(-180m, out _));
        Assert.False(Longitude.TryCreate(181m, out _));
        Assert.False(HeightCm.TryCreate(-1m, out _));
        Assert.False(WeightKg.TryCreate(-1m, out _));
        Assert.False(Age.TryCreate(-1, out _));
    }

    [Fact]
    public void TryCreate_RejectsNullStrings()
    {
        Assert.False(Url.TryCreate(null, out _));
        Assert.False(TimeZoneId.TryCreate(null, out _));
        Assert.False(FilePath.TryCreate(null, out _));
        Assert.False(MiddleName.TryCreate(null, out _));
        Assert.True(Url.TryCreate("https://example.com", out Url? url));
        Assert.NotNull(url);
    }

    [Fact]
    public void TryCreate_AcceptsBoundariesAndRejectsOutOfRangeValues()
    {
        Assert.True(Age.TryCreate(Age.MaxValue, out _));
        Assert.True(BirthYear.TryCreate(2000, out _));
        Assert.False(BirthYear.TryCreate(int.MaxValue, out _));
        Assert.True(TemperatureCelsius.TryCreate(TemperatureCelsius.MinValue, out _));
        Assert.False(TemperatureCelsius.TryCreate(TemperatureCelsius.MinValue - 1, out _));
        Assert.True(HeightCm.TryCreate(HeightCm.MaxValue, out HeightCm? height));
        Assert.Same(height, height.Clamp());
        Assert.True(WeightKg.TryCreate(WeightKg.MaxValue, out WeightKg? weight));
        Assert.Same(weight, weight.Clamp());
    }

    [Fact]
    public void TryCreate_ValidatesNonNullStrings()
    {
        Assert.True(TimeZoneId.TryCreate(TimeZoneInfo.Utc.Id, out _));
        Assert.False(TimeZoneId.TryCreate("", out _));
        Assert.True(FilePath.TryCreate("notes.txt", out _));
        Assert.False(FilePath.TryCreate("notes\0.txt", out _));
        Assert.True(MiddleName.TryCreate("Ada", out _));
        Assert.False(MiddleName.TryCreate(" ", out _));
        Assert.False(Url.TryCreate("relative", out _));
        Assert.False(Networking.HttpMethod.TryCreate(null, out _));
        Assert.False(Networking.HttpMethod.TryCreate("INVALID", out _));
        Assert.True(Networking.HttpMethod.TryCreate("get", out _));
    }

    [Fact]
    public void LongAndBlankInputsHaveDefinedNormalizationResults()
    {
        Iban tooLong = new(new string('A', 35));
        Assert.False(tooLong.IsValidChecksum());
        Assert.Empty(tooLong.GetCountryCode());
        Assert.Empty(new Iban("    ").ToFormattedString());
        Assert.Equal("1", new Isbn(new string('-', 65) + "1").ToNormalizedString());
        Assert.Equal("1", new PhoneNumber(new string(' ', 129) + "1").GetNormalized());
    }

    [Fact]
    public void Clamp_ReturnsSameInstanceWhenInRange()
    {
        Percentage percentage = new(50m);
        Assert.Same(percentage, percentage.Clamp());
        Assert.Equal(100m, new Percentage(150m).Clamp().Value);

        Latitude latitude = new(10m);
        Assert.Same(latitude, latitude.Clamp());
        Assert.Equal(-90m, new Latitude(-100m).Clamp().Value);
    }
}
