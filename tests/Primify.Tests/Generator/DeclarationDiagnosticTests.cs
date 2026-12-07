namespace Primify.Generator.Tests.Generator;

public class DeclarationDiagnosticTests
{
    [Test]
    public async Task When_WrapperIsGeneric_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial record struct GenericWrapper<T>;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("generic wrappers");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_ContainingTypeIsGeneric_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            public partial class GenericContainer<T>
                            {
                                [Primify<int>]
                                public partial record struct Inner;
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("generic wrappers");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_WrapperIsStatic_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public static partial class StaticWrapper;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("static types");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_WrapperIsAbstract_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public abstract partial class AbstractWrapper;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("abstract types");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_WrapperIsFileLocal_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            file partial record struct FileWrapper;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("file-local types");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_WrapperIsRefLike_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public ref partial struct RefWrapper;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("ref-like types");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_WrapperIsNotPartial_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public record struct NonPartialWrapper;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("must be partial");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_NestedWrapperIsInaccessible_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            public partial class Outer
                            {
                                [Primify<int>]
                                private partial struct Inner;
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("must be accessible");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_WrapperWrapsItself_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<SelfWrapper>]
                            public partial struct SelfWrapper;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("cannot wrap itself");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_WrappedTypeIsStatic_Should_ReportPrit005()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<StaticWrapped>]
                            public partial struct StaticWrapper;

                            public static class StaticWrapped
                            {
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT005")).IsTrue();
        await Assert.That(output.DiagnosticMessage("PRIT005")).Contains("static wrapped types");
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }

    [Test]
    public async Task When_ContainingTypeIsNotPartial_Should_ReportPrit004()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            public class Outer
                            {
                                [Primify<int>]
                                public partial struct Inner;
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT004")).IsTrue();
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }
}
