namespace Primify.Generator.Tests.Runtime;

public class TryFromTests
{
    [Test]
    public async Task When_TryFromReceivesValidValue_Should_ReturnTrueAndValue()
    {
        //Arrange
        const int value = 5;

        //Act
        var succeeded = IntStructWithHooks.TryFrom(value, out var result);

        //Assert
        await Assert.That(succeeded).IsTrue();
        await Assert.That(result.Value).IsEqualTo(value);
    }

    [Test]
    public async Task When_TryFromReceivesInvalidValueForStruct_Should_ReturnFalseAndDefault()
    {
        //Arrange
        const int value = 101;

        //Act
        var succeeded = IntStructWithHooks.TryFrom(value, out var result);

        //Assert
        await Assert.That(succeeded).IsFalse();
        await Assert.That(result).IsEqualTo(default(IntStructWithHooks));
    }

    [Test]
    public async Task When_TryFromReceivesInvalidValueForClass_Should_ReturnFalseAndNull()
    {
        //Arrange
        const string value = "abcd";

        //Act
        var succeeded = StringClassWithHooks.TryFrom(value, out var result);

        //Assert
        await Assert.That(succeeded).IsFalse();
        await Assert.That(result).IsNull();
    }

    [Test]
    public async Task When_TryFromReceivesNullReference_Should_ReturnFalse()
    {
        //Arrange
        string? value = null;

        //Act
        var succeeded = StringClassWithHooks.TryFrom(value!, out var result);

        //Assert
        await Assert.That(succeeded).IsFalse();
        await Assert.That(result).IsNull();
    }

    [Test]
    public async Task When_TryFromReceivesValidValueForClass_Should_ReturnTrueAndValue()
    {
        //Arrange
        const string value = " ok ";

        //Act
        var succeeded = StringClassWithHooks.TryFrom(value, out var result);

        //Assert
        await Assert.That(succeeded).IsTrue();
        await Assert.That(result!.Value).IsEqualTo("ok");
    }
}
