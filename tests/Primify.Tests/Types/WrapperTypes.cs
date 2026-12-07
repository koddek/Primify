using Primify.Attributes;

namespace Primify.Generator.Tests.Types;

// Plain struct wrappers: the generator writes ToString and equality for these.

[Primify<int>]
public partial struct IntStruct;

[Primify<string>]
public partial struct StringStruct;

[Primify<double>]
public partial struct DoubleStruct;

[Primify<float>]
public partial struct FloatStruct;

[Primify<Half>]
public partial struct HalfStruct;

[Primify<DateTimeOffset>]
public partial struct DateTimeOffsetStruct;

[Primify<int?>]
public partial struct NullableIntStruct;

// Plain class wrappers: reference-type wrapper behavior (null guards, MaybeNullWhen results).

[Primify<int>]
public partial class IntClass;

[Primify<string>]
public partial class StringClass;

// Record wrappers: the compiler owns equality; the generator still owns the factories.

[Primify<int>]
public partial record class IntRecordClass;

[Primify<int>]
public readonly partial record struct IntRecordStruct;

[Primify<string>]
public readonly partial record struct StringRecordStruct;

// Hook-bearing wrappers.

[Primify<int>]
public partial struct IntStructWithHooks
{
    private static int Normalize(int value) => value < 0 ? 0 : value;

    private static void Validate(int value)
    {
        if (value > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }
    }
}

[Primify<string>]
public partial struct StringStructWithHooks
{
    private static string Normalize(string value) => value.Trim();

    private static void Validate(string value)
    {
        if (value.Length > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }
    }
}

[Primify<string>]
public partial class StringClassWithHooks
{
    private static string Normalize(string value) => value.Trim();

    private static void Validate(string value)
    {
        if (value.Length > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }
    }
}

[Primify<string>]
public partial struct NullNormalizingStruct
{
    private static string Normalize(string value) => null!;
}
