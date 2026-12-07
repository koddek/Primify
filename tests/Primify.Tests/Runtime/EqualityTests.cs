namespace Primify.Generator.Tests.Runtime;

public class EqualityTests
{
    [Test]
    public async Task When_StructWrappersHoldEqualValues_Should_BeEqualAndShareHashCode()
    {
        //Arrange
        var first = IntStruct.From(9);
        var second = IntStruct.From(9);

        //Act
        var equal = first == second;

        //Assert
        await Assert.That(equal).IsTrue();
        await Assert.That(first.Equals(second)).IsTrue();
        await Assert.That(first.GetHashCode()).IsEqualTo(second.GetHashCode());
    }

    [Test]
    public async Task When_StructWrappersHoldDifferentValues_Should_NotBeEqual()
    {
        //Arrange
        var first = IntStruct.From(1);
        var second = IntStruct.From(2);

        //Act
        var equal = first == second;

        //Assert
        await Assert.That(equal).IsFalse();
        await Assert.That(first != second).IsTrue();
    }

    [Test]
    public async Task When_ClassWrappersAreComparedToNull_Should_HandleNull()
    {
        //Arrange
        IntClass? missing = null;
        var present = IntClass.From(1);

        //Act / Assert
        await Assert.That(missing == null).IsTrue();
        await Assert.That(present != missing).IsTrue();
        await Assert.That(present.Equals(missing)).IsFalse();
    }

    [Test]
    public async Task When_FloatingPointWrappersHoldNaN_Should_CompareEqualToThemselves()
    {
        //Arrange
        var doubleWrapper = DoubleStruct.From(double.NaN);
        var floatWrapper = FloatStruct.From(float.NaN);
        var halfWrapper = HalfStruct.From(Half.NaN);

        //Act / Assert: the primitive operators are not reflexive for NaN, the wrappers must be.
        await Assert.That(doubleWrapper.Equals(DoubleStruct.From(double.NaN))).IsTrue();
        await Assert.That(floatWrapper.Equals(FloatStruct.From(float.NaN))).IsTrue();
        await Assert.That(halfWrapper.Equals(HalfStruct.From(Half.NaN))).IsTrue();
    }

    [Test]
    public async Task When_RecordWrapperHoldsEqualValue_Should_UseCompilerEquality()
    {
        //Arrange
        var first = IntRecordStruct.From(4);
        var second = IntRecordStruct.From(4);

        //Act / Assert
        await Assert.That(first == second).IsTrue();
        await Assert.That(first.GetHashCode()).IsEqualTo(second.GetHashCode());
    }

    [Test]
    public async Task When_NullableValueWrapperHoldsNull_Should_CompareAndHash()
    {
        //Arrange
        var first = NullableIntStruct.From(null);
        var second = NullableIntStruct.From(null);

        //Act / Assert
        await Assert.That(first.Equals(second)).IsTrue();
        await Assert.That(first.GetHashCode()).IsEqualTo(second.GetHashCode());
    }

    [Test]
    public async Task When_WrappersAreStoredInHashSet_Should_Deduplicate()
    {
        //Arrange
        var set = new HashSet<IntStruct> { IntStruct.From(4), IntStruct.From(4) };

        //Act
        var count = set.Count;

        //Assert
        await Assert.That(count).IsEqualTo(1);
    }
}
