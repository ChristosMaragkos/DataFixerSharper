using System.Globalization;
using System.Numerics;
using WhiteTowerGames.DataFixerSharper.Abstractions;
using WhiteTowerGames.DataFixerSharper.Json;

namespace WhiteTowerGames.DataFixerSharper.Tests.DynamicOps;

public class NumberBaseOps
{
    [Fact]
    public void CreateNumeric_RoundTrips_AllSignedAndUnsignedIntegerTypes()
    {
        AssertRoundTrip<sbyte>(-42);
        AssertRoundTrip<byte>(42);
        AssertRoundTrip<short>(-1234);
        AssertRoundTrip<ushort>(1234);
        AssertRoundTrip<int>(-123456);
        AssertRoundTrip<uint>(123456);
        AssertRoundTrip<long>(-123456789);
        AssertRoundTrip<ulong>(123456789);
    }

    [Fact]
    public void CreateNumeric_RoundTrips_FloatingPointAndDecimalTypes()
    {
        AssertRoundTrip<float>(12.5f);
        AssertRoundTrip<double>(-12345.6789d);
        AssertRoundTrip<decimal>(123456789.987654321m);
    }

    [Fact]
    public void CreateNumeric_RoundTrips_BigInteger()
    {
        AssertRoundTrip(BigInteger.Parse(
            "123456789012345678901234567890",
            NumberStyles.Integer,
            CultureInfo.InvariantCulture));
    }

    [Fact]
    public void CreateNumeric_PreservesDecimalInvariantJsonText()
    {
        var value = JsonOps.CreateNumeric(123456789.987654321m);

        Assert.Equal("123456789.987654321", value.ToJsonString());
    }

    [Fact]
    public void GetNumber_ReturnsFailure_ForOverflowingInteger()
    {
        JsonByteBuffer value = "300"u8.ToArray();

        var result = JsonOps.GetNumber<sbyte>(value);

        Assert.True(result.IsError);
    }

    [Fact]
    public void GetNumber_ReturnsFailure_ForNonNumberJsonValue()
    {
        var value = JsonOps.CreateString("42");

        var result = JsonOps.GetNumber<int>(value);

        Assert.True(result.IsError);
    }

    [Fact]
    public void GetNumber_ParsesExponentForFloatingPointType()
    {
        JsonByteBuffer value = "1.25e2"u8.ToArray();

        var result = JsonOps.GetNumber<double>(value);

        Assert.False(result.IsError);
        Assert.Equal(125d, result.GetOrThrow());
    }

    [Fact]
    public void DynamicOpsExtensions_CreateMethods_UseGenericNumericFormatting()
    {
        Assert.Equal("-42", DynamicOpsExtensions.CreateInt32<JsonOps, JsonByteBuffer>(-42).ToJsonString());
        Assert.Equal("42", DynamicOpsExtensions.CreateUInt32<JsonOps, JsonByteBuffer>(42).ToJsonString());
        Assert.Equal("12.5", DynamicOpsExtensions.CreateFloat<JsonOps, JsonByteBuffer>(12.5f).ToJsonString());
        Assert.Equal("-12345.6789", DynamicOpsExtensions.CreateDouble<JsonOps, JsonByteBuffer>(-12345.6789d).ToJsonString());
    }

    [Fact]
    public void DynamicOpsExtensions_GetMethods_UseGenericNumericParsing()
    {
        var intValue = JsonOps.CreateNumeric(-42);
        var uintValue = JsonOps.CreateNumeric(42u);
        var floatValue = JsonOps.CreateNumeric(12.5f);
        var doubleValue = JsonOps.CreateNumeric(-12345.6789d);

        Assert.Equal(-42, DynamicOpsExtensions.GetInt32<JsonOps, JsonByteBuffer>(intValue).GetOrThrow());
        Assert.Equal(42u, DynamicOpsExtensions.GetUInt32<JsonOps, JsonByteBuffer>(uintValue).GetOrThrow());
        Assert.Equal(12.5f, DynamicOpsExtensions.GetFloat<JsonOps, JsonByteBuffer>(floatValue).GetOrThrow());
        Assert.Equal(-12345.6789d, DynamicOpsExtensions.GetDouble<JsonOps, JsonByteBuffer>(doubleValue).GetOrThrow());
    }

    private static void AssertRoundTrip<TNumber>(TNumber value)
        where TNumber : INumberBase<TNumber>, IUtf8SpanFormattable, IUtf8SpanParsable<TNumber>
    {
        var encoded = JsonOps.CreateNumeric(value);
        var decoded = JsonOps.GetNumber<TNumber>(encoded);

        Assert.False(decoded.IsError);
        Assert.Equal(value, decoded.GetOrThrow());
    }
}
