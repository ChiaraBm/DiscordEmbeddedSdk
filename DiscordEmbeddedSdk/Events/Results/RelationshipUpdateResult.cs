using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>RELATIONSHIP_UPDATE</c> event fires,
/// containing the updated relationship between the current user and another user.
/// Requires the <c>relationships.read</c> scope.
/// </summary>
public class RelationshipUpdateResult
{
    /// <summary>
    /// The unique ID of the relationship.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; }

    /// <summary>
    /// The type of relationship. <c>0</c> = None, <c>1</c> = Friend, <c>2</c> = Blocked,
    /// <c>3</c> = Pending Incoming, <c>4</c> = Pending Outgoing, <c>5</c> = Implicit, <c>6</c> = Suggestion.
    /// </summary>
    [JsonPropertyName("type")]
    public int Type { get; set; }

    /// <summary>
    /// The user this relationship is with.
    /// </summary>
    [JsonPropertyName("user")]
    public User User { get; set; }

    /// <summary>
    /// The nickname assigned to this user by the current user, or <c>null</c> if none is set.
    /// </summary>
    [JsonPropertyName("nickname")]
    public string? Nickname { get; set; }

    /// <summary>
    /// The ISO8601 timestamp indicating when this relationship was established, or <c>null</c> if not available.
    /// </summary>
    [JsonPropertyName("since")]
    public string? Since { get; set; }
}
