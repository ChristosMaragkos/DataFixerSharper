using WhiteTowerGames.DataFixerSharper.Codecs;
using WhiteTowerGames.DataFixerSharper.Codecs.PrimitiveCodec;

namespace WhiteTowerGames.DataFixerSharper;

public static class BuiltinCodecs
{
    public static readonly ICodec<sbyte> Int8 = new NumberCodec<sbyte>();
    public static readonly ICodec<byte> UInt8 = new NumberCodec<byte>();

    public static readonly ICodec<short> Int16 = new NumberCodec<short>();
    public static readonly ICodec<ushort> UInt16 = new NumberCodec<ushort>();

    public static readonly ICodec<int> Int32 = new NumberCodec<int>();
    public static readonly ICodec<uint> UInt32 = new NumberCodec<uint>();

    public static readonly ICodec<long> Int64 = new NumberCodec<long>();
    public static readonly ICodec<ulong> UInt64 = new NumberCodec<ulong>();

    public static readonly ICodec<float> Float = new NumberCodec<float>();

    public static readonly ICodec<double> Double = new NumberCodec<double>();

    public static readonly ICodec<string> String = new StringCodec();

    public static readonly ICodec<bool> Bool = new BoolCodec();
}
