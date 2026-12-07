namespace Primify.Generator.Tests.Runtime;

public class FromTests
{
    [Test]
    public async Task When_FromReceivesValidValue_Should_ReturnWrapperWithValue()
    {
        //Arrange
        const int value = 42;

        //Act
        var wrapper = IntStruct.From(value);

        //Assert
        await Assert.That(wrapper.Value).IsEqualTo(value);
    }

    [Test]
    public async Task When_FromReceivesNullReference_Should_ThrowArgumentNullException()
    {
        //Arrange
        string? value = null;

        //Act
        var exception = await Assert.ThrowsAsync<ArgumentNullException>(
            async () => { _ = StringStruct.From(value!); });

        //Assert
        await Assert.That(exception!.ParamName).IsEqualTo("value");
    }

    [Test]
    public async Task When_NormalizeReturnsNull_Should_ThrowArgumentNullException()
    {
        //Arrange
        const string value = "value";

        //Act
        var exception = await Assert.ThrowsAsync<ArgumentNullException>(
            async () => { _ = NullNormalizingStruct.From(value); });

        //Assert
        await Assert.That(exception!.Message).Contains("Normalize returned null");
    }

    [Test]
    public async Task When_ValidateRejectsValue_Should_PropagateTheException()
    {
        //Arrange
        const int value = 101;

        //Act
        var exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            async () => { _ = IntStructWithHooks.From(value); });

        //Assert
        await Assert.That(exception!.ParamName).IsEqualTo("value");
    }

    [Test]
    public async Task When_NormalizeAndValidateAreBothDeclared_Should_FeedValidateTheNormalizedValue()
    {
        //Arrange: the raw input is longer than the validated maximum, so this only succeeds when
        //Normalize (trim) runs before Validate (length check).
        const string raw = " ab ";

        //Act
        var wrapper = StringStructWithHooks.From(raw);

        //Assert
        await Assert.That(wrapper.Value).IsEqualTo("ab");
    }
}
