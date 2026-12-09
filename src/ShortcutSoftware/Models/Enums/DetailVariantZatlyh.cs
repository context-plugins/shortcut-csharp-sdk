using System;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Enum;

namespace ShortcutSoftware.Models.Enums;

/// <summary>
/// The amount of detail included in each result item.
///    "full" will include all descriptions and comments and more fields on
///    related items such as pull requests, branches and tasks.
///    "slim" omits larger fulltext fields such as descriptions and comments
///    and only references related items by id.
///    The default is "full".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetailVariantZatlyh>))]
public sealed class DetailVariantZatlyh : OpenStringEnum<DetailVariantZatlyh>
{
    private DetailVariantZatlyh(string value) : base(value)
    {
    }

    public static readonly DetailVariantZatlyh Full = new("full");

    public static readonly DetailVariantZatlyh Slim = new("slim");

    public TResult Match<TResult>(Func<TResult> onFull, Func<TResult> onSlim, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Full => onFull(),
            _ when this == Slim => onSlim(),
            _ => otherwise(Value)
        };

    public void Match(Action onFull, Action onSlim, Action<string> otherwise)
    {
        if (this == Full) onFull();
        else if (this == Slim) onSlim();
        else otherwise(Value);
    }
}
