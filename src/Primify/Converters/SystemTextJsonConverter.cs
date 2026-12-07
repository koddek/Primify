namespace Primify.Converters;

using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

/// <summary>
/// A reflection-free JSON converter for Primify wrapper types using System.Text.Json.
/// The generator attaches it to every wrapper via
/// <c>[JsonConverter(typeof(SystemTextJsonConverter&lt;TWrapper,TValue&gt;))]</c>.
/// </summary>
/// <remarks>
/// Reads deserialize the inner value first, then rebuild the wrapper through
/// <see cref="IPrimify{TSelf, TValue}.From(TValue)"/> — so invalid payloads throw the wrapper's
/// validation exception instead of producing an unvalidated instance. System.Text.Json resolves JSON
/// <c>null</c> before calling this converter for a reference-type wrapper, which therefore reads back as
/// <see langword="null"/>. A value-type wrapper has no such representation, so it rejects the token with a
/// <see cref="JsonException"/> that names the wrapper instead of the primitive it wraps; the exception is a
/// wrapper around <c>Nullable&lt;T&gt;</c>, where JSON <c>null</c> is a real value.
/// </remarks>
/// <typeparam name="TWrapper">The generated wrapper type.</typeparam>
/// <typeparam name="TValue">The underlying primitive type.</typeparam>
public sealed class SystemTextJsonConverter<TWrapper, TValue> : JsonConverter<TWrapper>
    where TWrapper : IPrimify<TWrapper, TValue>
{
    // Converter instances are cached per JsonSerializerOptions, so resolving the inner type info once
    // removes a metadata lookup from every read and write. The options reference is compared because a
    // converter instance may be shared between options objects through Converters collections.
    private JsonSerializerOptions? _cachedOptions;
    private JsonTypeInfo<TValue>? _cachedTypeInfo;

    /// <summary>
    /// Reads the bare primitive from the current JSON token and rebuilds a validated wrapper.
    /// </summary>
    /// <param name="reader">The JSON reader positioned at the value to convert.</param>
    /// <param name="typeToConvert">The wrapper type being deserialized.</param>
    /// <param name="options">The serializer options used for the inner value.</param>
    /// <returns>A wrapper instance rebuilt through <see cref="IPrimify{TSelf, TValue}.From(TValue)"/>.</returns>
    /// <exception cref="JsonException">
    /// The payload was JSON <c>null</c> and the wrapper cannot represent it.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The payload held a value that the wrapper's <c>Validate</c> hook rejected.
    /// </exception>
    public override TWrapper? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            // A wrapper around Nullable<T> can hold null, so the null token is its value. A non-nullable
            // value-type wrapper cannot represent it, and a reference-type wrapper never reaches this
            // converter for a null token because System.Text.Json resolves that first.
            if (Nullable.GetUnderlyingType(typeof(TValue)) is not null)
            {
                return TWrapper.From(default!);
            }

            throw new JsonException(
                $"Cannot read JSON null as {typeof(TWrapper)}. " +
                "Use a nullable wrapper property to represent a missing value.");
        }

        var innerValue = JsonSerializer.Deserialize(ref reader, GetTypeInfo(options));
        if (innerValue is null)
        {
            throw new JsonException(
                $"Cannot read the JSON payload as {typeof(TWrapper)}: the payload does not contain a {typeof(TValue).Name} value.");
        }

        return TWrapper.From(innerValue);
    }

    /// <summary>
    /// Writes only the wrapped primitive, keeping payloads flat.
    /// </summary>
    /// <param name="writer">The writer to serialize to.</param>
    /// <param name="value">The wrapper whose underlying value is written.</param>
    /// <param name="options">The serializer options forwarded for the inner value.</param>
    public override void Write(Utf8JsonWriter writer, TWrapper value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value.Value, GetTypeInfo(options));

    private JsonTypeInfo<TValue> GetTypeInfo(JsonSerializerOptions options)
    {
        var cached = _cachedTypeInfo;
        if (cached is not null && ReferenceEquals(options, _cachedOptions))
        {
            return cached;
        }

        cached = (JsonTypeInfo<TValue>)options.GetTypeInfo(typeof(TValue));
        _cachedTypeInfo = cached;
        _cachedOptions = options;
        return cached;
    }
}
