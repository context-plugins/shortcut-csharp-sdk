using System;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Enum;

namespace ShortcutSoftware.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContentType>))]
public sealed class ContentType : OpenStringEnum<ContentType>
{
    private ContentType(string value) : base(value)
    {
    }

    public static readonly ContentType ApplicationJson = new("application/json");

    public TResult Match<TResult>(Func<TResult> onApplicationJson, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApplicationJson => onApplicationJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplicationJson, Action<string> otherwise)
    {
        if (this == ApplicationJson) onApplicationJson();
        else otherwise(Value);
    }
}
