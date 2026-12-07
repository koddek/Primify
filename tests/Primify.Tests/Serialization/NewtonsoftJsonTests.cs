namespace Primify.Generator.Tests.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Bson;

public class NewtonsoftJsonTests
{
    [Test]
    public async Task When_NewtonsoftJsonRoundTripsWrapper_Should_PreserveValue()
    {
        //Arrange
        var expected = IntStruct.From(42);

        //Act
        var json = JsonConvert.SerializeObject(expected);
        var actual = JsonConvert.DeserializeObject<IntStruct>(json);

        //Assert
        await Assert.That(json).IsEqualTo("42");
        await Assert.That(actual.Value).IsEqualTo(expected.Value);
    }

    [Test]
    public async Task When_NewtonsoftJsonRoundTripsDateTimeOffset_Should_PreserveOffset()
    {
        //Arrange
        var expected = new DateTimeOffset(2026, 8, 25, 13, 45, 59, TimeSpan.FromHours(5.5));

        //Act
        var json = JsonConvert.SerializeObject(DateTimeOffsetStruct.From(expected));
        var actual = JsonConvert.DeserializeObject<DateTimeOffsetStruct>(json);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
        await Assert.That(actual.Value.Offset).IsEqualTo(expected.Offset);
    }

    [Test]
    public async Task When_BsonWriterRoundTripsWrapper_Should_PreserveValue()
    {
        //Arrange
        var expected = IntStruct.From(7);
        using var stream = new MemoryStream();

        //Act
        using (var writer = new BsonDataWriter(stream) { CloseOutput = false })
        {
            new JsonSerializer().Serialize(writer, expected);
        }

        stream.Position = 0;
        using var reader = new BsonDataReader(stream);
        reader.Read();
        var actual = new JsonSerializer().Deserialize<IntStruct>(reader);

        //Assert
        await Assert.That(actual.Value).IsEqualTo(expected.Value);
    }

    [Test]
    public async Task When_BsonWriterRoundTripsDateTimeOffset_Should_PreserveOffset()
    {
        //Arrange
        var expected = new DateTimeOffset(2026, 8, 25, 13, 45, 59, TimeSpan.FromHours(5.5));
        using var stream = new MemoryStream();

        //Act
        using (var writer = new BsonDataWriter(stream) { CloseOutput = false })
        {
            new JsonSerializer().Serialize(writer, DateTimeOffsetStruct.From(expected));
        }

        stream.Position = 0;
        using var reader = new BsonDataReader(stream);
        reader.Read();
        var actual = new JsonSerializer().Deserialize<DateTimeOffsetStruct>(reader);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
        await Assert.That(actual.Value.Offset).IsEqualTo(expected.Offset);
    }

    [Test]
    public async Task When_BsonPayloadHasWrongProperty_Should_ThrowJsonSerializationException()
    {
        //Arrange
        using var stream = new MemoryStream();
        using (var writer = new BsonDataWriter(stream) { CloseOutput = false })
        {
            writer.WriteStartObject();
            writer.WritePropertyName("Wrong");
            writer.WriteValue(7);
            writer.WriteEndObject();
        }

        stream.Position = 0;
        using var reader = new BsonDataReader(stream);
        reader.Read();

        //Act / Assert
        await Assert.ThrowsAsync<JsonSerializationException>(
            async () => { _ = new JsonSerializer().Deserialize<IntStruct>(reader); });
    }
}
