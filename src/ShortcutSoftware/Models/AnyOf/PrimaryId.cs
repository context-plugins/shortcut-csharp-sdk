using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models.AnyOf;

/// <summary>
/// The ID of the primary entity that has changed, if applicable.
/// </summary>
[JsonConverter(typeof(PrimaryIdConverter))]
public record PrimaryId
{
    private readonly Optional<Guid> _guidValue;

    private readonly Optional<long> _longValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private PrimaryId(Optional<Guid> guidValue, Optional<long> longValue, Optional<UnknownArm> unknownValue)
    {
        _guidValue = guidValue;
        _longValue = longValue;
        _unknownValue = unknownValue;
    }

    public static PrimaryId Guid(Guid value) => new(Optional<Guid>.Some(value), default, default);

    public static PrimaryId Long(long value) => new(default, Optional<long>.Some(value), default);

    internal static PrimaryId Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetGuid(out Guid value) => _guidValue.TryGetValue(out value);

    public bool TryGetLong(out long value) => _longValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator PrimaryId(Guid value) => Guid(value);

    public static implicit operator PrimaryId(long value) => Long(value);

    public TResult Match<TResult>(Func<Guid, TResult> onGuid,
        Func<long, TResult> onLong,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGuid(out var guidValue) => onGuid(guidValue),
            _ when TryGetLong(out var longValue) => onLong(longValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(PrimaryId)} holds no value.")
        };

    public void Match(Action<Guid> onGuid, Action<long> onLong, Action<JsonElement> otherwise)
    {
        if (TryGetGuid(out var guidValue)) onGuid(guidValue);
        else if (TryGetLong(out var longValue)) onLong(longValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(PrimaryId)} holds no value.");
    }

    public virtual bool Equals(PrimaryId? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetGuid(out var value) => other.TryGetGuid(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLong(out var value) => other.TryGetLong(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetGuid(out var guidValue))
        {
            hash.Add(0);
            hash.AddValue(guidValue);
        }
        else if (TryGetLong(out var longValue))
        {
            hash.Add(1);
            hash.AddValue(longValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class PrimaryIdConverter : JsonConverter<PrimaryId>
{
    public override PrimaryId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Guid>(root, options, out var guidValue))
        {
            return PrimaryId.Guid(guidValue);
        }
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt64(out var longValue))
            {
                return PrimaryId.Long(longValue);
            }
        }
        return PrimaryId.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, PrimaryId value, JsonSerializerOptions options)
    {
        if (value.TryGetGuid(out var guidValue))
        {
            JsonSerializer.Serialize(writer, guidValue, options);
        }
        else if (value.TryGetLong(out var longValue))
        {
            JsonSerializer.Serialize(writer, longValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(PrimaryId)} contains no valid value to serialize.");
        }
    }
}
