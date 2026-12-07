namespace Primify.Generator.Tests.Runtime;

public class NestedWrapperTests
{
    [Test]
    public async Task When_NestedWrapperIsCreated_Should_ConvertToContainingProperty()
    {
        //Arrange
        var male = new IUsers.Male();

        //Act
        male.Id = (IUsers.Male.MaleId)"male-2";
        string value = male.Id;

        //Assert
        await Assert.That(male.Id.Value).IsEqualTo("male-2");
        await Assert.That(value).IsEqualTo("male-2");
    }

    [Test]
    public async Task When_NestedWrapperLivesInStruct_Should_ConvertToPrimitive()
    {
        //Arrange
        var id = (NestedStructContainer.InnerStructId)42;

        //Act
        int value = id;

        //Assert
        await Assert.That(value).IsEqualTo(42);
    }

    [Test]
    public async Task When_NestedWrapperLivesInRecordClass_Should_ConvertToPrimitive()
    {
        //Arrange
        var id = (NestedRecordClassContainer.InnerRecordClassId)"inner";

        //Act
        string value = id;

        //Assert
        await Assert.That(value).IsEqualTo("inner");
    }
}
