namespace Primify.Generator.Tests.Serialization;

using Primify.Converters;

/// <summary>
/// Exercises every LiteDB storage bridge through a real database. Each test owns its database (an
/// in-memory stream) and its mapper, so the whole class runs in parallel with everything else.
/// </summary>
public class LiteDbTests
{
    [Test]
    public async Task When_LiteDbStoresStringWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<StringRecordStruct>>("string_values");
        var expected = StringRecordStruct.From("hello");

        //Act
        collection.Insert(new LiteDbDocument<StringRecordStruct> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual).IsNotNull();
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresBooleanWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<BoolValue>>("bool_values");
        var expected = BoolValue.From(true);

        //Act
        collection.Insert(new LiteDbDocument<BoolValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresNarrowingIntegerWrapper_Should_RoundTripCheckedCast()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<ByteValue>>("byte_values");
        var expected = ByteValue.From(200);

        //Act
        collection.Insert(new LiteDbDocument<ByteValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresCharacterWrapper_Should_RoundTripInt32()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<CharValue>>("char_values");
        var expected = CharValue.From('X');

        //Act
        collection.Insert(new LiteDbDocument<CharValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresLongWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<LongValue>>("long_values");
        var expected = LongValue.From(-9_000_000_000L);

        //Act
        collection.Insert(new LiteDbDocument<LongValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresUnsignedIntWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<UIntValue>>("uint_values");
        var expected = UIntValue.From(4_000_000_000u);

        //Act
        collection.Insert(new LiteDbDocument<UIntValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresUnsignedLongWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<ULongValue>>("ulong_values");
        var expected = ULongValue.From(9_000_000_000ul);

        //Act
        collection.Insert(new LiteDbDocument<ULongValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresDoubleWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<DoubleValue>>("double_values");
        var expected = DoubleValue.From(199.88d);

        //Act
        collection.Insert(new LiteDbDocument<DoubleValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresSingleWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<FloatValue>>("float_values");
        var expected = FloatValue.From(1.5f);

        //Act
        collection.Insert(new LiteDbDocument<FloatValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresHalfWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<HalfValue>>("half_values");
        var expected = HalfValue.From((Half)2.5f);

        //Act
        collection.Insert(new LiteDbDocument<HalfValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresDecimalWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<DecimalValue>>("decimal_values");
        var expected = DecimalValue.From(1234.56m);

        //Act
        collection.Insert(new LiteDbDocument<DecimalValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresGuidWrapper_Should_RoundTrip()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<GuidValue>>("guid_values");
        var expected = GuidValue.From(Guid.NewGuid());

        //Act
        collection.Insert(new LiteDbDocument<GuidValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresUnspecifiedDateTime_Should_TreatItAsUtc()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<DateTimeValue>>("datetime_values");
        var expected = new DateTime(2026, 8, 25, 13, 45, 59, DateTimeKind.Unspecified);

        //Act
        collection.Insert(new LiteDbDocument<DateTimeValue> { Id = 1, Value = DateTimeValue.From(expected) });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value.Value.Kind).IsEqualTo(DateTimeKind.Utc);
        await Assert.That(actual.Value.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresLocalDateTime_Should_ConvertToUtc()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<DateTimeValue>>("datetime_local_values");
        var local = new DateTime(2026, 8, 25, 13, 45, 59, DateTimeKind.Local);

        //Act
        collection.Insert(new LiteDbDocument<DateTimeValue> { Id = 1, Value = DateTimeValue.From(local) });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value.Value.Kind).IsEqualTo(DateTimeKind.Utc);
        await Assert.That(actual.Value.Value).IsEqualTo(local.ToUniversalTime());
    }

    [Test]
    public async Task When_LiteDbStoresTimeSpanWrapper_Should_RoundTripTicks()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<TimeSpanValue>>("timespan_values");
        var expected = TimeSpanValue.From(new TimeSpan(1, 2, 3, 4, 567));

        //Act
        collection.Insert(new LiteDbDocument<TimeSpanValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresTimeOnlyWrapper_Should_RoundTripTicks()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<TimeOnlyValue>>("timeonly_values");
        var expected = TimeOnlyValue.From(new TimeOnly(13, 45, 59, 123));

        //Act
        collection.Insert(new LiteDbDocument<TimeOnlyValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresDateOnlyWrapper_Should_RoundTripUtcMidnight()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<DateOnlyValue>>("dateonly_values");
        var expected = DateOnlyValue.From(new DateOnly(2026, 8, 25));

        //Act
        collection.Insert(new LiteDbDocument<DateOnlyValue> { Id = 1, Value = expected });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value).IsEqualTo(expected);
    }

    [Test]
    public async Task When_LiteDbStoresDateTimeOffsetWrapper_Should_PreserveOffsetAndTicks()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<DateTimeOffsetValue>>("dto_values");
        var expected = new DateTimeOffset(2026, 8, 25, 13, 45, 59, TimeSpan.FromHours(5.5)).AddTicks(1_234);

        //Act
        collection.Insert(new LiteDbDocument<DateTimeOffsetValue> { Id = 1, Value = DateTimeOffsetValue.From(expected) });
        var actual = collection.FindById(1);

        //Assert
        await Assert.That(actual!.Value.Value).IsEqualTo(expected);
        await Assert.That(actual.Value.Value.Offset).IsEqualTo(expected.Offset);
    }

    [Test]
    public async Task When_DateTimeOffsetIsStored_Should_WriteTickBasedDocument()
    {
        //Arrange
        var mapper = new BsonMapper();
        LiteDbRegistration.Register(mapper);
        var expected = new DateTimeOffset(2026, 8, 25, 13, 45, 59, TimeSpan.FromHours(5.5));

        //Act
        var document = mapper.Serialize(DateTimeOffsetValue.From(expected)).AsDocument;

        //Assert
        await Assert.That(document["UtcTicks"].AsInt64).IsEqualTo(expected.UtcTicks);
        await Assert.That(document["OffsetTicks"].AsInt64).IsEqualTo(expected.Offset.Ticks);
    }

    [Test]
    public async Task When_LiteDbStoresNullableWrapper_Should_KeepUnsetAndSetValuesDistinct()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<NullableIntValue>>("nullable_values");

        //Act
        collection.Insert(new LiteDbDocument<NullableIntValue> { Id = 1, Value = NullableIntValue.From(null) });
        collection.Insert(new LiteDbDocument<NullableIntValue> { Id = 2, Value = NullableIntValue.From(7) });
        var unset = collection.FindById(1);
        var set = collection.FindById(2);

        //Assert
        await Assert.That(unset!.Value.Value).IsNull();
        await Assert.That(set!.Value.Value).IsEqualTo(7);
    }

    [Test]
    public async Task When_LiteDbQueriesByWrapperProperty_Should_MatchThroughTheMapping()
    {
        //Arrange
        using var db = new LiteDatabase(new MemoryStream());
        var collection = db.GetCollection<LiteDbDocument<IntStruct>>("query_values");
        var expected = IntStruct.From(42);
        collection.Insert(new LiteDbDocument<IntStruct> { Id = 1, Value = expected });
        collection.Insert(new LiteDbDocument<IntStruct> { Id = 2, Value = IntStruct.From(7) });

        //Act
        var found = collection.FindOne(document => document.Value == expected);

        //Assert
        await Assert.That(found).IsNotNull();
        await Assert.That(found!.Id).IsEqualTo(1);
    }

    [Test]
    public async Task When_LiteDbHasNoBridgeForWrappedType_Should_FallBackToPocoShape()
    {
        //Arrange
        var mapper = new BsonMapper();
        LiteDbRegistration.Register(mapper);
        var expected = UnsupportedLiteDbWrapper.From(new UnsupportedLiteDbValue("value"));

        //Act
        var serialized = mapper.Serialize(expected);

        //Assert
        await Assert.That(serialized.IsDocument).IsTrue();
    }

    [Test]
    public async Task When_StoredValueHasWrongBsonType_Should_ThrowDescribedFormatException()
    {
        //Arrange
        var mapper = new BsonMapper();
        LiteDbRegistration.Register(mapper);

        //Act
        var exception = await Assert.ThrowsAsync<FormatException>(
            async () => { _ = mapper.Deserialize<StringRecordStruct>(new BsonValue(123)); });

        //Assert
        await Assert.That(exception!.Message).Contains("StringRecordStruct");
    }

    [Test]
    public async Task When_StoredNumberOverflowsNarrowingCast_Should_ThrowDescribedFormatException()
    {
        //Arrange
        var mapper = new BsonMapper();
        LiteDbRegistration.Register(mapper);

        //Act
        var exception = await Assert.ThrowsAsync<FormatException>(
            async () => { _ = mapper.Deserialize<ByteValue>(new BsonValue(300)); });

        //Assert
        await Assert.That(exception!.Message).Contains("ByteValue");
    }

    [Test]
    public async Task When_UnsignedLongExceedsLongRange_Should_ThrowOverflowOnSerialize()
    {
        //Arrange
        var mapper = new BsonMapper();
        LiteDbRegistration.Register(mapper);
        var value = ULongValue.From(ulong.MaxValue);

        //Act / Assert
        await Assert.ThrowsAsync<OverflowException>(async () => { _ = mapper.Serialize(value); });
    }

    [Test]
    public async Task When_DateTimeOffsetDocumentIsMalformed_Should_ThrowDescribedFormatException()
    {
        //Arrange
        var mapper = new BsonMapper();
        LiteDbRegistration.Register(mapper);
        var malformed = new BsonDocument { ["UtcTicks"] = new BsonValue(1L) };

        //Act
        var exception = await Assert.ThrowsAsync<FormatException>(
            async () => { _ = mapper.Deserialize<DateTimeOffsetValue>(malformed); });

        //Assert
        await Assert.That(exception!.Message).Contains("DateTimeOffsetValue");
    }
}
