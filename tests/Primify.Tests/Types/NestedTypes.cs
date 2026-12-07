using Primify.Attributes;

namespace Primify.Generator.Tests.Types;

// A wrapper nested in an interface: the generated part must reopen the interface and stay usable.
public partial interface IUsers
{
    public sealed partial record Male
    {
        public MaleId Id { get; set; }

        [Primify<string>]
        public readonly partial record struct MaleId;
    }

    public sealed partial record Female
    {
        public FemaleId Id { get; set; }

        [Primify<string>]
        public readonly partial record struct FemaleId;
    }
}

// A wrapper nested in a struct.
public partial struct NestedStructContainer
{
    public InnerStructId Id { get; set; }

    [Primify<int>]
    public partial struct InnerStructId;
}

// A wrapper nested in a record class.
public partial record class NestedRecordClassContainer
{
    public InnerRecordClassId Id { get; set; } = null!;

    [Primify<string>]
    public sealed partial record class InnerRecordClassId;
}
