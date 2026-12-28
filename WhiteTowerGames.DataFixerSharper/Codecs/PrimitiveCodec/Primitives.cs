using System.Numerics;
using WhiteTowerGames.DataFixerSharper.Abstractions;

namespace WhiteTowerGames.DataFixerSharper.Codecs.PrimitiveCodec;

internal class NumberCodec<TNumber> : ICodec<TNumber> where TNumber : INumberBase<TNumber>
{
    public DataResult<(TNumber, TFormat)> Decode<TOps, TFormat>(TFormat input)
        where TOps : IDynamicOps<TFormat>
        where TFormat : struct
    {
        var num = TOps.GetNumber<TNumber>(input);
        if (num.IsError)
            return DataResult<(TNumber, TFormat)>.Fail(num.ErrorMessage);

        return DataResult<(TNumber, TFormat)>.Success((num.GetOrThrow(), input));
    }

    public DataResult<TFormat> Encode<TOps, TFormat>(TNumber input, TFormat prefix)
        where TOps : IDynamicOps<TFormat>
        where TFormat : struct
    {
        TOps.WriteContent(prefix, TOps.CreateNumeric(input));
        return DataResult<TFormat>.Success(prefix);
    }
}

internal class BoolCodec : ICodec<bool>
{
    public DataResult<(bool, TFormat)> Decode<TOps, TFormat>(TFormat input)
        where TOps : IDynamicOps<TFormat>
        where TFormat : struct
    {
        var bl = TOps.GetBool(input);
        if (bl.IsError)
            return DataResult<(bool, TFormat)>.Fail(bl.ErrorMessage);

        return DataResult<(bool, TFormat)>.Success((bl.GetOrThrow(), input));
    }

    public DataResult<TFormat> Encode<TOps, TFormat>(bool input, TFormat prefix)
        where TOps : IDynamicOps<TFormat>
        where TFormat : struct
    {
        TOps.WriteBool(prefix, input);
        return DataResult<TFormat>.Success(prefix);
    }
}

internal class StringCodec : ICodec<string>
{
    public DataResult<(string, TFormat)> Decode<TOps, TFormat>(TFormat input)
        where TOps : IDynamicOps<TFormat>
        where TFormat : struct
    {
        var str = TOps.GetString(input);
        if (str.IsError)
            return DataResult<(string, TFormat)>.Fail(str.ErrorMessage);

        return DataResult<(string, TFormat)>.Success((str.GetOrThrow(), input));
    }

    public DataResult<TFormat> Encode<TOps, TFormat>(string input, TFormat prefix)
        where TOps : IDynamicOps<TFormat>
        where TFormat : struct
    {
        TOps.WriteString(prefix, input);
        return DataResult<TFormat>.Success(prefix);
    }
}
