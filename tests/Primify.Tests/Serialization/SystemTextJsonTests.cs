namespace Primify.Generator.Tests.Serialization;

using System.Text.Json;

public class SystemTextJsonTests
{
    [Test]
    public async Task When_SystemTextJsonRoundTripsStructWrapper_Should_PreserveValue()
    {
        //Arrange
        var expected = IntStruct.From(42);

        //Act
        var json = JsonSerializer.Serialize(expected);
        var actual = JsonSerializer.Deserialize<IntStruct>(json);

        //Assert
        await Assert.That(json).IsEqualTo("42");
        await Assert.That(actual.Value).IsEqualTo(expected.Value);
    }

    [Test]
    public async Task When_SystemTextJsonRoundTripsClassWrapper_Should_PreserveValue()
    {
        //Arrange
        var expected = StringClass.From("hello");

        //Act
        var json = JsonSerializer.Serialize(expected);
        var actual = JsonSerializer.Deserialize<StringClass>(json);

        //Assert
        await Assert.That(json).IsEqualTo("\"hello\"");
        await Assert.That(actual!.Value).IsEqualTo(expected.Value);
    }

    [Test]
    public async Task When_SystemTextJsonReadsNullForClassWrapper_Should_ReturnNull()
    {
        //Act
        var actual = JsonSerializer.Deserialize<StringClass>("null");

        //Assert
        await Assert.That(actual).IsNull();
    }

    [Test]
    public async Task When_SystemTextJsonReadsNullForValueWrapper_Should_ThrowJsonExceptionNamingWrapper()
    {
        //Act
        var exception = await Assert.ThrowsAsync<JsonException>(
            async () => { _ = JsonSerializer.Deserialize<IntStruct>("null"); });

        //Assert
        await Assert.That(exception!.Message).Contains("IntStruct");
        await Assert.That(exception.Message).DoesNotContain("System.Int32");
    }

    [Test]
    public async Task When_SystemTextJsonRoundTripsNullableValueWrapperNull_Should_PreserveNull()
    {
        //Arrange
        var expected = NullableIntStruct.From(null);

        //Act
        var json = JsonSerializer.Serialize(expected);
        var actual = JsonSerializer.Deserialize<NullableIntStruct>(json);

        //Assert
        await Assert.That(json).IsEqualTo("null");
        await Assert.That(actual.Value).IsNull();
    }

    [Test]
    public async Task When_SystemTextJsonSerializesNullableWrapperProperty_Should_PreserveNull()
    {
        //Arrange
        var document = new NullableWrapperDocument { Quantity = null };

        //Act
        var json = JsonSerializer.Serialize(document);
        var actual = JsonSerializer.Deserialize<NullableWrapperDocument>(json);

        //Assert
        await Assert.That(actual!.Quantity).IsNull();
    }

    [Test]
    public async Task When_SystemTextJsonReadsInvalidPayload_Should_ThrowValidationException()
    {
        //Act / Assert: the converter rebuilds through From, so validation runs on deserialization.
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            async () => { _ = JsonSerializer.Deserialize<StringStructWithHooks>("\"abcd\""); });
    }

    [Test]
    public async Task When_SystemTextJsonRoundTripsDateTimeOffset_Should_PreserveOffset()
    {
        //Arrange
        var expected = new DateTimeOffset(2026, 8, 25, 13, 45, 59, TimeSpan.FromHours(5.5));

        //Act
        var json = JsonSerializer.Serialize(DateTimeOffsetStruct.From(expected));
        var actual = JsonSerializer.Deserialize<DateTimeOffsetStruct>(json);

        //Assert
        await Assert.That(actual.Value).IsEqualTo(expected);
        await Assert.That(actual.Value.Offset).IsEqualTo(expected.Offset);
    }

    private sealed class NullableWrapperDocument
    {
        public IntStruct? Quantity { get; set; }
    }
}
