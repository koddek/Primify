namespace Primify.Generator.Tests.Generator;

public class HostileConsumerTests
{
    [Test]
    public async Task When_ConsumerDeclaresAdapterNamespaceType_Should_StillBindLibraryConverter()
    {
        //Arrange: without global::-qualified emission this compilation fails with CS0104, because the
        //consumer's converter competes with the real one for the same name and arity.
        const string code = """
                            using Primify.Attributes;

                            namespace Primify.Converters
                            {
                                public sealed class SystemTextJsonConverter<TWrapper, TValue>
                                {
                                }
                            }

                            namespace Snap
                            {
                                [Primify<int>]
                                public partial record struct HostileWrapper;
                            }
                            """;

        //Act
        var output = GeneratorHarness.Generate(code);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains("global::Primify.Converters.SystemTextJsonConverter<HostileWrapper, int>");
    }
}
