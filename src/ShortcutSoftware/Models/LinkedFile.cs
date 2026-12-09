using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// Linked files are stored on a third-party website and linked to one or more Stories. Shortcut currently supports linking files from Google Drive, Dropbox, Box, and by URL.
/// </summary>
public record LinkedFile
{
    /// <summary>
    /// The description of the file.
    /// </summary>
    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    /// <summary>
    /// A string description of this resource.
    /// </summary>
    [JsonPropertyName("entity_type")]
    public required string EntityType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IDs of the stories this file is attached to.
    /// </summary>
    [JsonPropertyName("story_ids")]
    public required IReadOnlyList<long> StoryIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>Deprecated:</c> use <c>member_mention_ids</c>.
    /// </summary>
    [JsonPropertyName("mention_ids")]
    public required IReadOnlyList<Guid> MentionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The members that are mentioned in the description of the file.
    /// </summary>
    [JsonPropertyName("member_mention_ids")]
    public required IReadOnlyList<Guid> MemberMentionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the linked file.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL of the file thumbnail, if the integration provided it.
    /// </summary>
    [JsonPropertyName("thumbnail_url")]
    public required string? ThumbnailUrl { get; init; }

    /// <summary>
    /// The integration type (e.g. google, dropbox, box).
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The filesize, if the integration provided it.
    /// </summary>
    [JsonPropertyName("size")]
    public required long? Size { get; init; }

    /// <summary>
    /// The UUID of the member that uploaded the file.
    /// </summary>
    [JsonPropertyName("uploader_id")]
    public required Guid UploaderId { get; init; }

    /// <summary>
    /// The content type of the image (e.g. txt/plain).
    /// </summary>
    [JsonPropertyName("content_type")]
    public required string? ContentType { get; init; }

    /// <summary>
    /// The time/date the LinkedFile was updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The groups that are mentioned in the description of the file.
    /// </summary>
    [JsonPropertyName("group_mention_ids")]
    public required IReadOnlyList<Guid> GroupMentionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the file.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    /// <summary>
    /// The URL of the file.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time/date the LinkedFile was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LinkedFile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && EntityType.ValueEquals(other.EntityType)
            && StoryIds.ValueEquals(other.StoryIds)
            && MentionIds.ValueEquals(other.MentionIds)
            && MemberMentionIds.ValueEquals(other.MemberMentionIds)
            && Name.ValueEquals(other.Name)
            && ThumbnailUrl.ValueEquals(other.ThumbnailUrl)
            && Type.ValueEquals(other.Type)
            && Size.ValueEquals(other.Size)
            && UploaderId.ValueEquals(other.UploaderId)
            && ContentType.ValueEquals(other.ContentType)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && GroupMentionIds.ValueEquals(other.GroupMentionIds)
            && Id.ValueEquals(other.Id)
            && Url.ValueEquals(other.Url)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(EntityType);
        hash.AddValue(StoryIds);
        hash.AddValue(MentionIds);
        hash.AddValue(MemberMentionIds);
        hash.AddValue(Name);
        hash.AddValue(ThumbnailUrl);
        hash.AddValue(Type);
        hash.AddValue(Size);
        hash.AddValue(UploaderId);
        hash.AddValue(ContentType);
        hash.AddValue(UpdatedAt);
        hash.AddValue(GroupMentionIds);
        hash.AddValue(Id);
        hash.AddValue(Url);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
