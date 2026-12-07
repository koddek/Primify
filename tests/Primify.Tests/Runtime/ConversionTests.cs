namespace Primify.Generator.Tests.Runtime;

public class ConversionTests
{
    [Test]
    public async Task When_ExplicitCastReceivesValidValue_Should_RunTheFromPipeline()
    {
        //Arrange
        const int value = 42;

        //Act
        var wrapper = (IntStructWithHooks)value;

        //Assert
        await Assert.That(wrapper.Value).IsEqualTo(value);
    }

    [Test]
    public async Task When_ExplicitCastReceivesInvalidValue_Should_Throw()
    {
        //Arrange
        const int value = 101;

        //Act / Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            async () => { _ = (IntStructWithHooks)value; });
    }

    [Test]
    public async Task When_ImplicitCastReadsWrapper_Should_ReturnUnderlyingValue()
    {
        //Arrange
        var wrapper = IntStruct.From(7);

        //Act
        int value = wrapper;

        //Assert
        await Assert.That(value).IsEqualTo(7);
    }

    [Test]
    public async Task When_ImplicitCastReadsNullClassWrapper_Should_ThrowArgumentNullException()
    {
        //Arrange
        IntClass? wrapper = null;

        //Act / Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            async () => { _ = (int)wrapper!; });
    }
}
