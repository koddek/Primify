namespace Primify.Generator.Tests.Generator;

public class HookDiagnosticTests
{
    [Test]
    public async Task When_NormalizeHasRefParameter_Should_ReportPrit002()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial record struct RefNormalizer
                            {
                                private static int Normalize(ref int value) => value;
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT002")).IsTrue();
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_NormalizeIsAProperty_Should_ReportPrit002()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial record struct NormalizeProperty
                            {
                                private static int Normalize => 1;
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT002")).IsTrue();
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_ValidateIsGeneric_Should_ReportPrit003()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial record struct GenericValidator
                            {
                                private static void Validate<T>(int value) { }
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT003")).IsTrue();
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }
}
