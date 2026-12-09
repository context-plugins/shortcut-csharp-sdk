using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models.AnyOf;

[JsonConverter(typeof(ActionHistoryConverter))]
public record ActionHistory
{
    private readonly Optional<HistoryActionPullRequest> _historyActionPullRequestValue;

    private readonly Optional<HistoryActionStoryLinkUpdate> _historyActionStoryLinkUpdateValue;

    private readonly Optional<HistoryActionStoryCreate> _historyActionStoryCreateValue;

    private readonly Optional<HistoryActionStoryUpdate> _historyActionStoryUpdateValue;

    private readonly Optional<HistoryActionStoryLinkCreate> _historyActionStoryLinkCreateValue;

    private readonly Optional<HistoryActionStoryLinkDelete> _historyActionStoryLinkDeleteValue;

    private readonly Optional<HistoryActionTaskUpdate> _historyActionTaskUpdateValue;

    private readonly Optional<HistoryActionBranchCreate> _historyActionBranchCreateValue;

    private readonly Optional<HistoryActionBranchMerge> _historyActionBranchMergeValue;

    private readonly Optional<HistoryActionBranchPush> _historyActionBranchPushValue;

    private readonly Optional<HistoryActionLabelCreate> _historyActionLabelCreateValue;

    private readonly Optional<HistoryActionProjectUpdate> _historyActionProjectUpdateValue;

    private readonly Optional<HistoryActionStoryDelete> _historyActionStoryDeleteValue;

    private readonly Optional<HistoryActionStoryCommentCreate> _historyActionStoryCommentCreateValue;

    private readonly Optional<HistoryActionTaskCreate> _historyActionTaskCreateValue;

    private readonly Optional<HistoryActionLabelDelete> _historyActionLabelDeleteValue;

    private readonly Optional<HistoryActionTaskDelete> _historyActionTaskDeleteValue;

    private readonly Optional<HistoryActionWorkspace2BulkUpdate> _historyActionWorkspace2BulkUpdateValue;

    private readonly Optional<HistoryActionLabelUpdate> _historyActionLabelUpdateValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ActionHistory(Optional<HistoryActionPullRequest> historyActionPullRequestValue,
        Optional<HistoryActionStoryLinkUpdate> historyActionStoryLinkUpdateValue,
        Optional<HistoryActionStoryCreate> historyActionStoryCreateValue,
        Optional<HistoryActionStoryUpdate> historyActionStoryUpdateValue,
        Optional<HistoryActionStoryLinkCreate> historyActionStoryLinkCreateValue,
        Optional<HistoryActionStoryLinkDelete> historyActionStoryLinkDeleteValue,
        Optional<HistoryActionTaskUpdate> historyActionTaskUpdateValue,
        Optional<HistoryActionBranchCreate> historyActionBranchCreateValue,
        Optional<HistoryActionBranchMerge> historyActionBranchMergeValue,
        Optional<HistoryActionBranchPush> historyActionBranchPushValue,
        Optional<HistoryActionLabelCreate> historyActionLabelCreateValue,
        Optional<HistoryActionProjectUpdate> historyActionProjectUpdateValue,
        Optional<HistoryActionStoryDelete> historyActionStoryDeleteValue,
        Optional<HistoryActionStoryCommentCreate> historyActionStoryCommentCreateValue,
        Optional<HistoryActionTaskCreate> historyActionTaskCreateValue,
        Optional<HistoryActionLabelDelete> historyActionLabelDeleteValue,
        Optional<HistoryActionTaskDelete> historyActionTaskDeleteValue,
        Optional<HistoryActionWorkspace2BulkUpdate> historyActionWorkspace2BulkUpdateValue,
        Optional<HistoryActionLabelUpdate> historyActionLabelUpdateValue,
        Optional<UnknownArm> unknownValue)
    {
        _historyActionPullRequestValue = historyActionPullRequestValue;
        _historyActionStoryLinkUpdateValue = historyActionStoryLinkUpdateValue;
        _historyActionStoryCreateValue = historyActionStoryCreateValue;
        _historyActionStoryUpdateValue = historyActionStoryUpdateValue;
        _historyActionStoryLinkCreateValue = historyActionStoryLinkCreateValue;
        _historyActionStoryLinkDeleteValue = historyActionStoryLinkDeleteValue;
        _historyActionTaskUpdateValue = historyActionTaskUpdateValue;
        _historyActionBranchCreateValue = historyActionBranchCreateValue;
        _historyActionBranchMergeValue = historyActionBranchMergeValue;
        _historyActionBranchPushValue = historyActionBranchPushValue;
        _historyActionLabelCreateValue = historyActionLabelCreateValue;
        _historyActionProjectUpdateValue = historyActionProjectUpdateValue;
        _historyActionStoryDeleteValue = historyActionStoryDeleteValue;
        _historyActionStoryCommentCreateValue = historyActionStoryCommentCreateValue;
        _historyActionTaskCreateValue = historyActionTaskCreateValue;
        _historyActionLabelDeleteValue = historyActionLabelDeleteValue;
        _historyActionTaskDeleteValue = historyActionTaskDeleteValue;
        _historyActionWorkspace2BulkUpdateValue = historyActionWorkspace2BulkUpdateValue;
        _historyActionLabelUpdateValue = historyActionLabelUpdateValue;
        _unknownValue = unknownValue;
    }

    public static ActionHistory HistoryActionPullRequest(HistoryActionPullRequest value) =>
        new(
            Optional<HistoryActionPullRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionStoryLinkUpdate(HistoryActionStoryLinkUpdate value) =>
        new(
            default,
            Optional<HistoryActionStoryLinkUpdate>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionStoryCreate(HistoryActionStoryCreate value) =>
        new(
            default,
            default,
            Optional<HistoryActionStoryCreate>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionStoryUpdate(HistoryActionStoryUpdate value) =>
        new(
            default,
            default,
            default,
            Optional<HistoryActionStoryUpdate>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionStoryLinkCreate(HistoryActionStoryLinkCreate value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<HistoryActionStoryLinkCreate>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionStoryLinkDelete(HistoryActionStoryLinkDelete value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionStoryLinkDelete>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionTaskUpdate(HistoryActionTaskUpdate value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionTaskUpdate>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionBranchCreate(HistoryActionBranchCreate value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionBranchCreate>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionBranchMerge(HistoryActionBranchMerge value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionBranchMerge>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionBranchPush(HistoryActionBranchPush value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionBranchPush>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionLabelCreate(HistoryActionLabelCreate value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionLabelCreate>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionProjectUpdate(HistoryActionProjectUpdate value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionProjectUpdate>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionStoryDelete(HistoryActionStoryDelete value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionStoryDelete>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionStoryCommentCreate(HistoryActionStoryCommentCreate value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionStoryCommentCreate>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionTaskCreate(HistoryActionTaskCreate value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionTaskCreate>.Some(value),
            default,
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionLabelDelete(HistoryActionLabelDelete value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionLabelDelete>.Some(value),
            default,
            default,
            default,
            default);

    public static ActionHistory HistoryActionTaskDelete(HistoryActionTaskDelete value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionTaskDelete>.Some(value),
            default,
            default,
            default);

    public static ActionHistory HistoryActionWorkspace2BulkUpdate(HistoryActionWorkspace2BulkUpdate value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionWorkspace2BulkUpdate>.Some(value),
            default,
            default);

    public static ActionHistory HistoryActionLabelUpdate(HistoryActionLabelUpdate value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<HistoryActionLabelUpdate>.Some(value),
            default);

    internal static ActionHistory Unknown(JsonElement value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetHistoryActionPullRequest([NotNullWhen(true)] out HistoryActionPullRequest? value) =>
        _historyActionPullRequestValue.TryGetValue(out value);

    public bool TryGetHistoryActionStoryLinkUpdate([NotNullWhen(true)] out HistoryActionStoryLinkUpdate? value) =>
        _historyActionStoryLinkUpdateValue.TryGetValue(out value);

    public bool TryGetHistoryActionStoryCreate([NotNullWhen(true)] out HistoryActionStoryCreate? value) =>
        _historyActionStoryCreateValue.TryGetValue(out value);

    public bool TryGetHistoryActionStoryUpdate([NotNullWhen(true)] out HistoryActionStoryUpdate? value) =>
        _historyActionStoryUpdateValue.TryGetValue(out value);

    public bool TryGetHistoryActionStoryLinkCreate([NotNullWhen(true)] out HistoryActionStoryLinkCreate? value) =>
        _historyActionStoryLinkCreateValue.TryGetValue(out value);

    public bool TryGetHistoryActionStoryLinkDelete([NotNullWhen(true)] out HistoryActionStoryLinkDelete? value) =>
        _historyActionStoryLinkDeleteValue.TryGetValue(out value);

    public bool TryGetHistoryActionTaskUpdate([NotNullWhen(true)] out HistoryActionTaskUpdate? value) =>
        _historyActionTaskUpdateValue.TryGetValue(out value);

    public bool TryGetHistoryActionBranchCreate([NotNullWhen(true)] out HistoryActionBranchCreate? value) =>
        _historyActionBranchCreateValue.TryGetValue(out value);

    public bool TryGetHistoryActionBranchMerge([NotNullWhen(true)] out HistoryActionBranchMerge? value) =>
        _historyActionBranchMergeValue.TryGetValue(out value);

    public bool TryGetHistoryActionBranchPush([NotNullWhen(true)] out HistoryActionBranchPush? value) =>
        _historyActionBranchPushValue.TryGetValue(out value);

    public bool TryGetHistoryActionLabelCreate([NotNullWhen(true)] out HistoryActionLabelCreate? value) =>
        _historyActionLabelCreateValue.TryGetValue(out value);

    public bool TryGetHistoryActionProjectUpdate([NotNullWhen(true)] out HistoryActionProjectUpdate? value) =>
        _historyActionProjectUpdateValue.TryGetValue(out value);

    public bool TryGetHistoryActionStoryDelete([NotNullWhen(true)] out HistoryActionStoryDelete? value) =>
        _historyActionStoryDeleteValue.TryGetValue(out value);

    public bool TryGetHistoryActionStoryCommentCreate([NotNullWhen(true)] out HistoryActionStoryCommentCreate? value) =>
        _historyActionStoryCommentCreateValue.TryGetValue(out value);

    public bool TryGetHistoryActionTaskCreate([NotNullWhen(true)] out HistoryActionTaskCreate? value) =>
        _historyActionTaskCreateValue.TryGetValue(out value);

    public bool TryGetHistoryActionLabelDelete([NotNullWhen(true)] out HistoryActionLabelDelete? value) =>
        _historyActionLabelDeleteValue.TryGetValue(out value);

    public bool TryGetHistoryActionTaskDelete([NotNullWhen(true)] out HistoryActionTaskDelete? value) =>
        _historyActionTaskDeleteValue.TryGetValue(out value);

    public bool TryGetHistoryActionWorkspace2BulkUpdate([NotNullWhen(true)] out HistoryActionWorkspace2BulkUpdate? value) =>
        _historyActionWorkspace2BulkUpdateValue.TryGetValue(out value);

    public bool TryGetHistoryActionLabelUpdate([NotNullWhen(true)] out HistoryActionLabelUpdate? value) =>
        _historyActionLabelUpdateValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ActionHistory(HistoryActionPullRequest value) => HistoryActionPullRequest(value);

    public static implicit operator ActionHistory(HistoryActionStoryLinkUpdate value) =>
        HistoryActionStoryLinkUpdate(value);

    public static implicit operator ActionHistory(HistoryActionStoryCreate value) => HistoryActionStoryCreate(value);

    public static implicit operator ActionHistory(HistoryActionStoryUpdate value) => HistoryActionStoryUpdate(value);

    public static implicit operator ActionHistory(HistoryActionStoryLinkCreate value) =>
        HistoryActionStoryLinkCreate(value);

    public static implicit operator ActionHistory(HistoryActionStoryLinkDelete value) =>
        HistoryActionStoryLinkDelete(value);

    public static implicit operator ActionHistory(HistoryActionTaskUpdate value) => HistoryActionTaskUpdate(value);

    public static implicit operator ActionHistory(HistoryActionBranchCreate value) => HistoryActionBranchCreate(value);

    public static implicit operator ActionHistory(HistoryActionBranchMerge value) => HistoryActionBranchMerge(value);

    public static implicit operator ActionHistory(HistoryActionBranchPush value) => HistoryActionBranchPush(value);

    public static implicit operator ActionHistory(HistoryActionLabelCreate value) => HistoryActionLabelCreate(value);

    public static implicit operator ActionHistory(HistoryActionProjectUpdate value) =>
        HistoryActionProjectUpdate(value);

    public static implicit operator ActionHistory(HistoryActionStoryDelete value) => HistoryActionStoryDelete(value);

    public static implicit operator ActionHistory(HistoryActionStoryCommentCreate value) =>
        HistoryActionStoryCommentCreate(value);

    public static implicit operator ActionHistory(HistoryActionTaskCreate value) => HistoryActionTaskCreate(value);

    public static implicit operator ActionHistory(HistoryActionLabelDelete value) => HistoryActionLabelDelete(value);

    public static implicit operator ActionHistory(HistoryActionTaskDelete value) => HistoryActionTaskDelete(value);

    public static implicit operator ActionHistory(HistoryActionWorkspace2BulkUpdate value) =>
        HistoryActionWorkspace2BulkUpdate(value);

    public static implicit operator ActionHistory(HistoryActionLabelUpdate value) => HistoryActionLabelUpdate(value);

    public TResult Match<TResult>(Func<HistoryActionPullRequest, TResult> onHistoryActionPullRequest,
        Func<HistoryActionStoryLinkUpdate, TResult> onHistoryActionStoryLinkUpdate,
        Func<HistoryActionStoryCreate, TResult> onHistoryActionStoryCreate,
        Func<HistoryActionStoryUpdate, TResult> onHistoryActionStoryUpdate,
        Func<HistoryActionStoryLinkCreate, TResult> onHistoryActionStoryLinkCreate,
        Func<HistoryActionStoryLinkDelete, TResult> onHistoryActionStoryLinkDelete,
        Func<HistoryActionTaskUpdate, TResult> onHistoryActionTaskUpdate,
        Func<HistoryActionBranchCreate, TResult> onHistoryActionBranchCreate,
        Func<HistoryActionBranchMerge, TResult> onHistoryActionBranchMerge,
        Func<HistoryActionBranchPush, TResult> onHistoryActionBranchPush,
        Func<HistoryActionLabelCreate, TResult> onHistoryActionLabelCreate,
        Func<HistoryActionProjectUpdate, TResult> onHistoryActionProjectUpdate,
        Func<HistoryActionStoryDelete, TResult> onHistoryActionStoryDelete,
        Func<HistoryActionStoryCommentCreate, TResult> onHistoryActionStoryCommentCreate,
        Func<HistoryActionTaskCreate, TResult> onHistoryActionTaskCreate,
        Func<HistoryActionLabelDelete, TResult> onHistoryActionLabelDelete,
        Func<HistoryActionTaskDelete, TResult> onHistoryActionTaskDelete,
        Func<HistoryActionWorkspace2BulkUpdate, TResult> onHistoryActionWorkspace2BulkUpdate,
        Func<HistoryActionLabelUpdate, TResult> onHistoryActionLabelUpdate,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetHistoryActionPullRequest(out var historyActionPullRequestValue) => onHistoryActionPullRequest(
                historyActionPullRequestValue),
            _ when TryGetHistoryActionStoryLinkUpdate(
                out var historyActionStoryLinkUpdateValue) => onHistoryActionStoryLinkUpdate(
                historyActionStoryLinkUpdateValue),
            _ when TryGetHistoryActionStoryCreate(out var historyActionStoryCreateValue) => onHistoryActionStoryCreate(
                historyActionStoryCreateValue),
            _ when TryGetHistoryActionStoryUpdate(out var historyActionStoryUpdateValue) => onHistoryActionStoryUpdate(
                historyActionStoryUpdateValue),
            _ when TryGetHistoryActionStoryLinkCreate(
                out var historyActionStoryLinkCreateValue) => onHistoryActionStoryLinkCreate(
                historyActionStoryLinkCreateValue),
            _ when TryGetHistoryActionStoryLinkDelete(
                out var historyActionStoryLinkDeleteValue) => onHistoryActionStoryLinkDelete(
                historyActionStoryLinkDeleteValue),
            _ when TryGetHistoryActionTaskUpdate(out var historyActionTaskUpdateValue) => onHistoryActionTaskUpdate(
                historyActionTaskUpdateValue),
            _ when TryGetHistoryActionBranchCreate(
                out var historyActionBranchCreateValue) => onHistoryActionBranchCreate(historyActionBranchCreateValue),
            _ when TryGetHistoryActionBranchMerge(out var historyActionBranchMergeValue) => onHistoryActionBranchMerge(
                historyActionBranchMergeValue),
            _ when TryGetHistoryActionBranchPush(out var historyActionBranchPushValue) => onHistoryActionBranchPush(
                historyActionBranchPushValue),
            _ when TryGetHistoryActionLabelCreate(out var historyActionLabelCreateValue) => onHistoryActionLabelCreate(
                historyActionLabelCreateValue),
            _ when TryGetHistoryActionProjectUpdate(
                out var historyActionProjectUpdateValue) => onHistoryActionProjectUpdate(
                historyActionProjectUpdateValue),
            _ when TryGetHistoryActionStoryDelete(out var historyActionStoryDeleteValue) => onHistoryActionStoryDelete(
                historyActionStoryDeleteValue),
            _ when TryGetHistoryActionStoryCommentCreate(
                out var historyActionStoryCommentCreateValue) => onHistoryActionStoryCommentCreate(
                historyActionStoryCommentCreateValue),
            _ when TryGetHistoryActionTaskCreate(out var historyActionTaskCreateValue) => onHistoryActionTaskCreate(
                historyActionTaskCreateValue),
            _ when TryGetHistoryActionLabelDelete(out var historyActionLabelDeleteValue) => onHistoryActionLabelDelete(
                historyActionLabelDeleteValue),
            _ when TryGetHistoryActionTaskDelete(out var historyActionTaskDeleteValue) => onHistoryActionTaskDelete(
                historyActionTaskDeleteValue),
            _ when TryGetHistoryActionWorkspace2BulkUpdate(
                out var historyActionWorkspace2BulkUpdateValue) => onHistoryActionWorkspace2BulkUpdate(
                historyActionWorkspace2BulkUpdateValue),
            _ when TryGetHistoryActionLabelUpdate(out var historyActionLabelUpdateValue) => onHistoryActionLabelUpdate(
                historyActionLabelUpdateValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ActionHistory)} holds no value.")
        };

    public void Match(Action<HistoryActionPullRequest> onHistoryActionPullRequest,
        Action<HistoryActionStoryLinkUpdate> onHistoryActionStoryLinkUpdate,
        Action<HistoryActionStoryCreate> onHistoryActionStoryCreate,
        Action<HistoryActionStoryUpdate> onHistoryActionStoryUpdate,
        Action<HistoryActionStoryLinkCreate> onHistoryActionStoryLinkCreate,
        Action<HistoryActionStoryLinkDelete> onHistoryActionStoryLinkDelete,
        Action<HistoryActionTaskUpdate> onHistoryActionTaskUpdate,
        Action<HistoryActionBranchCreate> onHistoryActionBranchCreate,
        Action<HistoryActionBranchMerge> onHistoryActionBranchMerge,
        Action<HistoryActionBranchPush> onHistoryActionBranchPush,
        Action<HistoryActionLabelCreate> onHistoryActionLabelCreate,
        Action<HistoryActionProjectUpdate> onHistoryActionProjectUpdate,
        Action<HistoryActionStoryDelete> onHistoryActionStoryDelete,
        Action<HistoryActionStoryCommentCreate> onHistoryActionStoryCommentCreate,
        Action<HistoryActionTaskCreate> onHistoryActionTaskCreate,
        Action<HistoryActionLabelDelete> onHistoryActionLabelDelete,
        Action<HistoryActionTaskDelete> onHistoryActionTaskDelete,
        Action<HistoryActionWorkspace2BulkUpdate> onHistoryActionWorkspace2BulkUpdate,
        Action<HistoryActionLabelUpdate> onHistoryActionLabelUpdate,
        Action<JsonElement> otherwise)
    {
        if (TryGetHistoryActionPullRequest(out var historyActionPullRequestValue)) onHistoryActionPullRequest(
            historyActionPullRequestValue);
        else if (TryGetHistoryActionStoryLinkUpdate(
            out var historyActionStoryLinkUpdateValue)) onHistoryActionStoryLinkUpdate(
            historyActionStoryLinkUpdateValue);
        else if (TryGetHistoryActionStoryCreate(out var historyActionStoryCreateValue)) onHistoryActionStoryCreate(
            historyActionStoryCreateValue);
        else if (TryGetHistoryActionStoryUpdate(out var historyActionStoryUpdateValue)) onHistoryActionStoryUpdate(
            historyActionStoryUpdateValue);
        else if (TryGetHistoryActionStoryLinkCreate(
            out var historyActionStoryLinkCreateValue)) onHistoryActionStoryLinkCreate(
            historyActionStoryLinkCreateValue);
        else if (TryGetHistoryActionStoryLinkDelete(
            out var historyActionStoryLinkDeleteValue)) onHistoryActionStoryLinkDelete(
            historyActionStoryLinkDeleteValue);
        else if (TryGetHistoryActionTaskUpdate(out var historyActionTaskUpdateValue)) onHistoryActionTaskUpdate(
            historyActionTaskUpdateValue);
        else if (TryGetHistoryActionBranchCreate(out var historyActionBranchCreateValue)) onHistoryActionBranchCreate(
            historyActionBranchCreateValue);
        else if (TryGetHistoryActionBranchMerge(out var historyActionBranchMergeValue)) onHistoryActionBranchMerge(
            historyActionBranchMergeValue);
        else if (TryGetHistoryActionBranchPush(out var historyActionBranchPushValue)) onHistoryActionBranchPush(
            historyActionBranchPushValue);
        else if (TryGetHistoryActionLabelCreate(out var historyActionLabelCreateValue)) onHistoryActionLabelCreate(
            historyActionLabelCreateValue);
        else if (TryGetHistoryActionProjectUpdate(
            out var historyActionProjectUpdateValue)) onHistoryActionProjectUpdate(historyActionProjectUpdateValue);
        else if (TryGetHistoryActionStoryDelete(out var historyActionStoryDeleteValue)) onHistoryActionStoryDelete(
            historyActionStoryDeleteValue);
        else if (TryGetHistoryActionStoryCommentCreate(
            out var historyActionStoryCommentCreateValue)) onHistoryActionStoryCommentCreate(
            historyActionStoryCommentCreateValue);
        else if (TryGetHistoryActionTaskCreate(out var historyActionTaskCreateValue)) onHistoryActionTaskCreate(
            historyActionTaskCreateValue);
        else if (TryGetHistoryActionLabelDelete(out var historyActionLabelDeleteValue)) onHistoryActionLabelDelete(
            historyActionLabelDeleteValue);
        else if (TryGetHistoryActionTaskDelete(out var historyActionTaskDeleteValue)) onHistoryActionTaskDelete(
            historyActionTaskDeleteValue);
        else if (TryGetHistoryActionWorkspace2BulkUpdate(
            out var historyActionWorkspace2BulkUpdateValue)) onHistoryActionWorkspace2BulkUpdate(
            historyActionWorkspace2BulkUpdateValue);
        else if (TryGetHistoryActionLabelUpdate(out var historyActionLabelUpdateValue)) onHistoryActionLabelUpdate(
            historyActionLabelUpdateValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ActionHistory)} holds no value.");
    }

    public virtual bool Equals(ActionHistory? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetHistoryActionPullRequest(out var value) => other.TryGetHistoryActionPullRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionStoryLinkUpdate(out var value) => other.TryGetHistoryActionStoryLinkUpdate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionStoryCreate(out var value) => other.TryGetHistoryActionStoryCreate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionStoryUpdate(out var value) => other.TryGetHistoryActionStoryUpdate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionStoryLinkCreate(out var value) => other.TryGetHistoryActionStoryLinkCreate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionStoryLinkDelete(out var value) => other.TryGetHistoryActionStoryLinkDelete(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionTaskUpdate(out var value) => other.TryGetHistoryActionTaskUpdate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionBranchCreate(out var value) => other.TryGetHistoryActionBranchCreate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionBranchMerge(out var value) => other.TryGetHistoryActionBranchMerge(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionBranchPush(out var value) => other.TryGetHistoryActionBranchPush(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionLabelCreate(out var value) => other.TryGetHistoryActionLabelCreate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionProjectUpdate(out var value) => other.TryGetHistoryActionProjectUpdate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionStoryDelete(out var value) => other.TryGetHistoryActionStoryDelete(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionStoryCommentCreate(out var value) => other.TryGetHistoryActionStoryCommentCreate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionTaskCreate(out var value) => other.TryGetHistoryActionTaskCreate(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionLabelDelete(out var value) => other.TryGetHistoryActionLabelDelete(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionTaskDelete(out var value) => other.TryGetHistoryActionTaskDelete(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionWorkspace2BulkUpdate(
                out var value) => other.TryGetHistoryActionWorkspace2BulkUpdate(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoryActionLabelUpdate(out var value) => other.TryGetHistoryActionLabelUpdate(
                    out var otherValue)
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

        if (TryGetHistoryActionPullRequest(out var historyActionPullRequestValue))
        {
            hash.Add(0);
            hash.AddValue(historyActionPullRequestValue);
        }
        else if (TryGetHistoryActionStoryLinkUpdate(out var historyActionStoryLinkUpdateValue))
        {
            hash.Add(1);
            hash.AddValue(historyActionStoryLinkUpdateValue);
        }
        else if (TryGetHistoryActionStoryCreate(out var historyActionStoryCreateValue))
        {
            hash.Add(2);
            hash.AddValue(historyActionStoryCreateValue);
        }
        else if (TryGetHistoryActionStoryUpdate(out var historyActionStoryUpdateValue))
        {
            hash.Add(3);
            hash.AddValue(historyActionStoryUpdateValue);
        }
        else if (TryGetHistoryActionStoryLinkCreate(out var historyActionStoryLinkCreateValue))
        {
            hash.Add(4);
            hash.AddValue(historyActionStoryLinkCreateValue);
        }
        else if (TryGetHistoryActionStoryLinkDelete(out var historyActionStoryLinkDeleteValue))
        {
            hash.Add(5);
            hash.AddValue(historyActionStoryLinkDeleteValue);
        }
        else if (TryGetHistoryActionTaskUpdate(out var historyActionTaskUpdateValue))
        {
            hash.Add(6);
            hash.AddValue(historyActionTaskUpdateValue);
        }
        else if (TryGetHistoryActionBranchCreate(out var historyActionBranchCreateValue))
        {
            hash.Add(7);
            hash.AddValue(historyActionBranchCreateValue);
        }
        else if (TryGetHistoryActionBranchMerge(out var historyActionBranchMergeValue))
        {
            hash.Add(8);
            hash.AddValue(historyActionBranchMergeValue);
        }
        else if (TryGetHistoryActionBranchPush(out var historyActionBranchPushValue))
        {
            hash.Add(9);
            hash.AddValue(historyActionBranchPushValue);
        }
        else if (TryGetHistoryActionLabelCreate(out var historyActionLabelCreateValue))
        {
            hash.Add(10);
            hash.AddValue(historyActionLabelCreateValue);
        }
        else if (TryGetHistoryActionProjectUpdate(out var historyActionProjectUpdateValue))
        {
            hash.Add(11);
            hash.AddValue(historyActionProjectUpdateValue);
        }
        else if (TryGetHistoryActionStoryDelete(out var historyActionStoryDeleteValue))
        {
            hash.Add(12);
            hash.AddValue(historyActionStoryDeleteValue);
        }
        else if (TryGetHistoryActionStoryCommentCreate(out var historyActionStoryCommentCreateValue))
        {
            hash.Add(13);
            hash.AddValue(historyActionStoryCommentCreateValue);
        }
        else if (TryGetHistoryActionTaskCreate(out var historyActionTaskCreateValue))
        {
            hash.Add(14);
            hash.AddValue(historyActionTaskCreateValue);
        }
        else if (TryGetHistoryActionLabelDelete(out var historyActionLabelDeleteValue))
        {
            hash.Add(15);
            hash.AddValue(historyActionLabelDeleteValue);
        }
        else if (TryGetHistoryActionTaskDelete(out var historyActionTaskDeleteValue))
        {
            hash.Add(16);
            hash.AddValue(historyActionTaskDeleteValue);
        }
        else if (TryGetHistoryActionWorkspace2BulkUpdate(out var historyActionWorkspace2BulkUpdateValue))
        {
            hash.Add(17);
            hash.AddValue(historyActionWorkspace2BulkUpdateValue);
        }
        else if (TryGetHistoryActionLabelUpdate(out var historyActionLabelUpdateValue))
        {
            hash.Add(18);
            hash.AddValue(historyActionLabelUpdateValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(19);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ActionHistoryConverter : JsonConverter<ActionHistory>
{
    public override ActionHistory Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<HistoryActionPullRequest>(
            root,
            options,
            out var historyActionPullRequestValue))
        {
            return ActionHistory.HistoryActionPullRequest(historyActionPullRequestValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionStoryLinkUpdate>(
            root,
            options,
            out var historyActionStoryLinkUpdateValue))
        {
            return ActionHistory.HistoryActionStoryLinkUpdate(historyActionStoryLinkUpdateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionStoryCreate>(
            root,
            options,
            out var historyActionStoryCreateValue))
        {
            return ActionHistory.HistoryActionStoryCreate(historyActionStoryCreateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionStoryUpdate>(
            root,
            options,
            out var historyActionStoryUpdateValue))
        {
            return ActionHistory.HistoryActionStoryUpdate(historyActionStoryUpdateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionStoryLinkCreate>(
            root,
            options,
            out var historyActionStoryLinkCreateValue))
        {
            return ActionHistory.HistoryActionStoryLinkCreate(historyActionStoryLinkCreateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionStoryLinkDelete>(
            root,
            options,
            out var historyActionStoryLinkDeleteValue))
        {
            return ActionHistory.HistoryActionStoryLinkDelete(historyActionStoryLinkDeleteValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionTaskUpdate>(root, options, out var historyActionTaskUpdateValue))
        {
            return ActionHistory.HistoryActionTaskUpdate(historyActionTaskUpdateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionBranchCreate>(
            root,
            options,
            out var historyActionBranchCreateValue))
        {
            return ActionHistory.HistoryActionBranchCreate(historyActionBranchCreateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionBranchMerge>(
            root,
            options,
            out var historyActionBranchMergeValue))
        {
            return ActionHistory.HistoryActionBranchMerge(historyActionBranchMergeValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionBranchPush>(root, options, out var historyActionBranchPushValue))
        {
            return ActionHistory.HistoryActionBranchPush(historyActionBranchPushValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionLabelCreate>(
            root,
            options,
            out var historyActionLabelCreateValue))
        {
            return ActionHistory.HistoryActionLabelCreate(historyActionLabelCreateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionProjectUpdate>(
            root,
            options,
            out var historyActionProjectUpdateValue))
        {
            return ActionHistory.HistoryActionProjectUpdate(historyActionProjectUpdateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionStoryDelete>(
            root,
            options,
            out var historyActionStoryDeleteValue))
        {
            return ActionHistory.HistoryActionStoryDelete(historyActionStoryDeleteValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionStoryCommentCreate>(
            root,
            options,
            out var historyActionStoryCommentCreateValue))
        {
            return ActionHistory.HistoryActionStoryCommentCreate(historyActionStoryCommentCreateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionTaskCreate>(root, options, out var historyActionTaskCreateValue))
        {
            return ActionHistory.HistoryActionTaskCreate(historyActionTaskCreateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionLabelDelete>(
            root,
            options,
            out var historyActionLabelDeleteValue))
        {
            return ActionHistory.HistoryActionLabelDelete(historyActionLabelDeleteValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionTaskDelete>(root, options, out var historyActionTaskDeleteValue))
        {
            return ActionHistory.HistoryActionTaskDelete(historyActionTaskDeleteValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionWorkspace2BulkUpdate>(
            root,
            options,
            out var historyActionWorkspace2BulkUpdateValue))
        {
            return ActionHistory.HistoryActionWorkspace2BulkUpdate(historyActionWorkspace2BulkUpdateValue);
        }
        if (JsonSerializer.TryDeserialize<HistoryActionLabelUpdate>(
            root,
            options,
            out var historyActionLabelUpdateValue))
        {
            return ActionHistory.HistoryActionLabelUpdate(historyActionLabelUpdateValue);
        }
        return ActionHistory.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ActionHistory value, JsonSerializerOptions options)
    {
        if (value.TryGetHistoryActionPullRequest(out var historyActionPullRequestValue))
        {
            JsonSerializer.Serialize(writer, historyActionPullRequestValue, options);
        }
        else if (value.TryGetHistoryActionStoryLinkUpdate(out var historyActionStoryLinkUpdateValue))
        {
            JsonSerializer.Serialize(writer, historyActionStoryLinkUpdateValue, options);
        }
        else if (value.TryGetHistoryActionStoryCreate(out var historyActionStoryCreateValue))
        {
            JsonSerializer.Serialize(writer, historyActionStoryCreateValue, options);
        }
        else if (value.TryGetHistoryActionStoryUpdate(out var historyActionStoryUpdateValue))
        {
            JsonSerializer.Serialize(writer, historyActionStoryUpdateValue, options);
        }
        else if (value.TryGetHistoryActionStoryLinkCreate(out var historyActionStoryLinkCreateValue))
        {
            JsonSerializer.Serialize(writer, historyActionStoryLinkCreateValue, options);
        }
        else if (value.TryGetHistoryActionStoryLinkDelete(out var historyActionStoryLinkDeleteValue))
        {
            JsonSerializer.Serialize(writer, historyActionStoryLinkDeleteValue, options);
        }
        else if (value.TryGetHistoryActionTaskUpdate(out var historyActionTaskUpdateValue))
        {
            JsonSerializer.Serialize(writer, historyActionTaskUpdateValue, options);
        }
        else if (value.TryGetHistoryActionBranchCreate(out var historyActionBranchCreateValue))
        {
            JsonSerializer.Serialize(writer, historyActionBranchCreateValue, options);
        }
        else if (value.TryGetHistoryActionBranchMerge(out var historyActionBranchMergeValue))
        {
            JsonSerializer.Serialize(writer, historyActionBranchMergeValue, options);
        }
        else if (value.TryGetHistoryActionBranchPush(out var historyActionBranchPushValue))
        {
            JsonSerializer.Serialize(writer, historyActionBranchPushValue, options);
        }
        else if (value.TryGetHistoryActionLabelCreate(out var historyActionLabelCreateValue))
        {
            JsonSerializer.Serialize(writer, historyActionLabelCreateValue, options);
        }
        else if (value.TryGetHistoryActionProjectUpdate(out var historyActionProjectUpdateValue))
        {
            JsonSerializer.Serialize(writer, historyActionProjectUpdateValue, options);
        }
        else if (value.TryGetHistoryActionStoryDelete(out var historyActionStoryDeleteValue))
        {
            JsonSerializer.Serialize(writer, historyActionStoryDeleteValue, options);
        }
        else if (value.TryGetHistoryActionStoryCommentCreate(out var historyActionStoryCommentCreateValue))
        {
            JsonSerializer.Serialize(writer, historyActionStoryCommentCreateValue, options);
        }
        else if (value.TryGetHistoryActionTaskCreate(out var historyActionTaskCreateValue))
        {
            JsonSerializer.Serialize(writer, historyActionTaskCreateValue, options);
        }
        else if (value.TryGetHistoryActionLabelDelete(out var historyActionLabelDeleteValue))
        {
            JsonSerializer.Serialize(writer, historyActionLabelDeleteValue, options);
        }
        else if (value.TryGetHistoryActionTaskDelete(out var historyActionTaskDeleteValue))
        {
            JsonSerializer.Serialize(writer, historyActionTaskDeleteValue, options);
        }
        else if (value.TryGetHistoryActionWorkspace2BulkUpdate(out var historyActionWorkspace2BulkUpdateValue))
        {
            JsonSerializer.Serialize(writer, historyActionWorkspace2BulkUpdateValue, options);
        }
        else if (value.TryGetHistoryActionLabelUpdate(out var historyActionLabelUpdateValue))
        {
            JsonSerializer.Serialize(writer, historyActionLabelUpdateValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ActionHistory)} contains no valid value to serialize.");
        }
    }
}
