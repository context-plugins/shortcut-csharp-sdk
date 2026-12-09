using System;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Enum;

namespace ShortcutSoftware.Models.Enums;

/// <summary>
/// The service this Identity is for.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type3>))]
public sealed class Type3 : OpenStringEnum<Type3>
{
    private Type3(string value) : base(value)
    {
    }

    public static readonly Type3 Slack = new("slack");

    public static readonly Type3 Github = new("github");

    public static readonly Type3 Gitlab = new("gitlab");

    public static readonly Type3 Bitbucket = new("bitbucket");

    public TResult Match<TResult>(Func<TResult> onSlack,
        Func<TResult> onGithub,
        Func<TResult> onGitlab,
        Func<TResult> onBitbucket,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Slack => onSlack(),
            _ when this == Github => onGithub(),
            _ when this == Gitlab => onGitlab(),
            _ when this == Bitbucket => onBitbucket(),
            _ => otherwise(Value)
        };

    public void Match(Action onSlack, Action onGithub, Action onGitlab, Action onBitbucket, Action<string> otherwise)
    {
        if (this == Slack) onSlack();
        else if (this == Github) onGithub();
        else if (this == Gitlab) onGitlab();
        else if (this == Bitbucket) onBitbucket();
        else otherwise(Value);
    }
}
