namespace Primify.Generator.Tests.Generator;

public class EmissionShapeTests
{
    [Test]
    public async Task When_DeclarationIsSupported_Should_EmitFullyQualifiedWrapper()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial struct Foo;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        var source = output.GeneratedText;
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(source).Contains("global::Primify.IPrimify<Foo, int>");
        await Assert.That(source).Contains("[global::System.Text.Json.Serialization.JsonConverter(typeof(global::Primify.Converters.SystemTextJsonConverter<Foo, int>))]");
        await Assert.That(source).Contains("public static explicit operator Foo(int value) => From(value);");
        await Assert.That(source).Contains("public static implicit operator int(Foo value) => value.Value;");
        await Assert.That(source).Contains("public static bool TryFrom(int value, out Foo result)");
        await Assert.That(source).Contains("public override string ToString() => Value.ToString();");
        await Assert.That(source).DoesNotContain("LiteDB");
        await Assert.That(source).DoesNotContain("Newtonsoft");
        await Assert.That(source.Split('\n').Any(static line => line.TrimStart(' ').StartsWith("using ", StringComparison.Ordinal))).IsFalse();
    }

    [Test]
    public async Task When_WrapperIsNested_Should_ReopenContainingTypes()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            public partial class Outer
                            {
                                [Primify<int>]
                                public partial record struct Inner;
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains("partial class Outer");
        await Assert.That(output.GeneratedText).Contains("partial record struct Inner");
    }

    [Test]
    public async Task When_NamespaceIsGlobal_Should_OmitNamespaceDeclaration()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            [Primify<int>]
                            public partial struct GlobalWrapper;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).DoesNotContain("namespace");
        await Assert.That(output.GeneratedText).Contains("partial struct GlobalWrapper");
    }

    [Test]
    public async Task When_TypeHasSeveralPartialDeclarations_Should_EmitOneWrapper()
    {
        //Arrange
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial record struct SplitWrapper;

                            public partial record struct SplitWrapper
                            {
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.Sources.Length).IsEqualTo(1);
        await Assert.That(output.GeneratedText).Contains("partial record struct SplitWrapper");
    }

    [Test]
    public async Task When_AttributeIsAliased_Should_StillGenerate()
    {
        //Arrange
        const string code = """
                            using P = Primify.Attributes.PrimifyAttribute<int>;

                            namespace Snap;

                            [P]
                            public partial struct AliasedWrapper;
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains("partial struct AliasedWrapper");
    }

    [Test]
    public async Task When_DuplicateAttributeIsApplied_Should_LetCompilerReportCs0579()
    {
        //Arrange: AllowMultiple is false, so the compiler owns this error.
        const string code = """
                            using Primify.Attributes;

                            namespace Snap;

                            [Primify<int>]
                            public partial record struct SplitWrapper;

                            [Primify<int>]
                            public partial record struct SplitWrapper
                            {
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert: the compiler owns CS0579, and the generator must not add a hint-name crash (CS8785)
        //or a second wrapper source on top of it.
        await Assert.That(output.HasDiagnostic("CS0579")).IsTrue();
        await Assert.That(output.HasDiagnostic("CS8785")).IsFalse();
        await Assert.That(output.Sources.Length).IsEqualTo(0);
    }
}
