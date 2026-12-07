namespace Primify.Generator.Tests.Generator;

public class ReservedMemberDiagnosticTests
{
    [Test]
    public async Task When_UserDeclaresValueMember_Should_ReportPrit006()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial record struct ReservedValue
                            {
                                public int Value => 1;
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT006")).IsTrue();
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_UserDeclaresWrappedConstructor_Should_ReportPrit006()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial struct ConstructorConflict
                            {
                                public ConstructorConflict(int value) { }
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT006")).IsTrue();
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_UserDeclaresToStringOnRecord_Should_ReportPrit006()
    {
        //Arrange: the generator owns ToString for every wrapper kind, records included.
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial record struct RecordToString
                            {
                                public override string ToString() => "custom";
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT006")).IsTrue();
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_RecordKeepsCompilerGeneratedToString_Should_NotReportPrit006()
    {
        //Arrange: the synthesized record ToString is implicitly declared and must not count as a conflict.
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial record struct PlainRecord;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT006")).IsFalse();
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains("partial record struct PlainRecord");
    }
}
