namespace Primify.Generator.Tests.Generator;

using LiteDB;
using Microsoft.CodeAnalysis;

public class SerializerAdapterTests
{
    private const string WrapperCode = """
                                        using Primify.Attributes;

                                        namespace Snap;

                                        [Primify<int>]
                                        public readonly partial record struct Foo;
                                        """;

    private const string UnsupportedWrapperCode = """
                                                   using Primify.Attributes;

                                                   namespace Snap;

                                                   public sealed record Custom(string Text);

                                                   [Primify<Custom>]
                                                   public partial record struct CustomWrapper;
                                                   """;

    [Test]
    public async Task When_NoSerializerPackageIsReferenced_Should_EmitOnlySystemTextJson()
    {
        //Act
        var output = GeneratorHarness.Generate(WrapperCode);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains("SystemTextJsonConverter<Foo, int>");
        await Assert.That(output.GeneratedText).DoesNotContain("LiteDB");
        await Assert.That(output.GeneratedText).DoesNotContain("Newtonsoft");
    }

    [Test]
    public async Task When_LiteDbIsReferenced_Should_EmitRegistration()
    {
        //Arrange
        var liteDbReference = MetadataReference.CreateFromFile(typeof(BsonMapper).Assembly.Location);

        //Act
        var output = GeneratorHarness.Generate(WrapperCode, liteDbReference);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains("global::LiteDB.BsonMapper.Global");
        await Assert.That(output.GeneratedText).Contains("mapper.RegisterType<global::Snap.Foo>(");
        await Assert.That(output.GeneratedText).Contains("serialize: wrapper => new global::LiteDB.BsonValue((int)wrapper.Value)");
        await Assert.That(output.GeneratedText).Contains("deserialize: bson => global::Snap.Foo.From(Parse0(bson)));");
        await Assert.That(output.GeneratedText).Contains("private static int Parse0(global::LiteDB.BsonValue bson)");
    }

    [Test]
    public async Task When_LiteDbWrapperHasNoBridge_Should_ReportPrit007AndSkipRegistration()
    {
        //Arrange
        var liteDbReference = MetadataReference.CreateFromFile(typeof(BsonMapper).Assembly.Location);

        //Act
        var output = GeneratorHarness.Generate(UnsupportedWrapperCode, liteDbReference);

        //Assert
        await Assert.That(output.HasDiagnostic("PRIT007")).IsTrue();
        await Assert.That(output.GeneratedText).DoesNotContain("RegisterType<global::Snap.CustomWrapper>");
    }

    [Test]
    public async Task When_NewtonsoftJsonIsReferenced_Should_EmitConverterAttribute()
    {
        //Arrange
        var newtonsoftReference = MetadataReference.CreateFromFile(typeof(Newtonsoft.Json.JsonConvert).Assembly.Location);

        //Act
        var output = GeneratorHarness.Generate(WrapperCode, newtonsoftReference);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains("[global::Newtonsoft.Json.JsonConverter(typeof(global::Primify.Converters.NewtonsoftJsonConverter<Foo, int>))]");
        await Assert.That(output.GeneratedText).Contains("class NewtonsoftJsonConverter<TWrapper, TValue>");
        await Assert.That(output.GeneratedText).DoesNotContain("BsonDataWriter");
    }

    [Test]
    public async Task When_NewtonsoftJsonBsonIsReferenced_Should_EmitBsonBranches()
    {
        //Arrange
        var newtonsoftReference = MetadataReference.CreateFromFile(typeof(Newtonsoft.Json.JsonConvert).Assembly.Location);
        var bsonReference = MetadataReference.CreateFromFile(typeof(Newtonsoft.Json.Bson.BsonDataWriter).Assembly.Location);

        //Act
        var output = GeneratorHarness.Generate(WrapperCode, newtonsoftReference, bsonReference);

        //Assert
        await Assert.That(output.HasErrors).IsFalse();
        await Assert.That(output.GeneratedText).Contains("BsonDataWriter");
    }
}
