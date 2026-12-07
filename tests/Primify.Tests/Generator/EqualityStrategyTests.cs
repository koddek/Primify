namespace Primify.Generator.Tests.Generator;

public class EqualityStrategyTests
{
    [Test]
    [Arguments("string", "global::System.String.Equals(Value, other.Value, global::System.StringComparison.Ordinal)")]
    [Arguments("System.String", "global::System.String.Equals(Value, other.Value, global::System.StringComparison.Ordinal)")]
    [Arguments("int", "Value == other.Value")]
    [Arguments("System.Guid", "Value == other.Value")]
    [Arguments("System.DateTimeOffset", "Value == other.Value")]
    [Arguments("nint", "Value == other.Value")]
    [Arguments("double", "global::System.Collections.Generic.EqualityComparer<double>.Default.Equals(Value, other.Value)")]
    [Arguments("float", "global::System.Collections.Generic.EqualityComparer<float>.Default.Equals(Value, other.Value)")]
    [Arguments("System.Half", "global::System.Collections.Generic.EqualityComparer<global::System.Half>.Default.Equals(Value, other.Value)")]
    public async Task When_WrappedTypeIsSpelledDifferently_Should_ResolveEqualityFromTheSymbol(
        string wrappedType,
        string expectedEquality)
    {
        //Arrange
        var code = $$"""
                     using Primify.Attributes;

                     namespace Snap;

                     [Primify<{{wrappedType}}>]
                     public partial struct Strategy;
                     """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains(expectedEquality);
    }

    [Test]
    public async Task When_WrappedTypeIsACustomStruct_Should_FallBackToEqualityComparer()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            public readonly record struct Money(long Cents);

                            [Primify<Money>]
                            public partial struct Price;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains(
            "global::System.Collections.Generic.EqualityComparer<global::Snap.Money>.Default.Equals(Value, other.Value)");
    }
}
