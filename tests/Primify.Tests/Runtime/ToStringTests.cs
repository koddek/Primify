namespace Primify.Generator.Tests.Runtime;

public class ToStringTests
{
    [Test]
    public async Task When_PlainStructWrapperIsPrinted_Should_ReturnBareValue()
    {
        //Arrange
        var wrapper = IntStruct.From(42);

        //Act
        var text = wrapper.ToString();

        //Assert
        await Assert.That(text).IsEqualTo("42");
    }

    [Test]
    public async Task When_ClassWrapperIsPrinted_Should_ReturnBareValue()
    {
        //Arrange
        var wrapper = StringClass.From("hello");

        //Act
        var text = wrapper.ToString();

        //Assert
        await Assert.That(text).IsEqualTo("hello");
    }

    [Test]
    public async Task When_RecordWrapperIsPrinted_Should_ReturnBareValue()
    {
        //Arrange
        var wrapper = IntRecordClass.From(7);

        //Act
        var text = wrapper.ToString();

        //Assert
        await Assert.That(text).IsEqualTo("7");
    }

    [Test]
    public async Task When_DefaultStringStructIsPrinted_Should_ReturnEmpty()
    {
        //Arrange
        StringStruct wrapper = default;

        //Act
        var text = wrapper.ToString();

        //Assert
        await Assert.That(text).IsEqualTo(string.Empty);
    }
}
