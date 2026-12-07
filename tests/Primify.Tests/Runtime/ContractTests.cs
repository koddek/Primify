namespace Primify.Generator.Tests.Runtime;

using Primify;

public class ContractTests
{
    [Test]
    public async Task When_GenericHelperConstrainsOnIPrimify_Should_UseFromTryFromValueAndEquality()
    {
        //Arrange
        const int value = 42;

        //Act
        var wrapper = CreateValidated<IntStruct, int>(value);
        var rejected = IntStructWithHooks.TryFrom(101, out _);

        //Assert
        await Assert.That(wrapper.Value).IsEqualTo(value);
        await Assert.That(wrapper.Equals(IntStruct.From(value))).IsTrue();
        await Assert.That(rejected).IsFalse();
    }

    private static TSelf CreateValidated<TSelf, TValue>(TValue value)
        where TSelf : IPrimify<TSelf, TValue>
    {
        if (!TSelf.TryFrom(value, out var result))
        {
            throw new ArgumentException("The value was rejected.", nameof(value));
        }

        return result;
    }
}
