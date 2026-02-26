using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>QUEST_ENROLLMENT_STATUS_UPDATE</c> event fires,
/// containing the updated enrollment status of the current user for a Discord quest.
/// </summary>
public class QuestEnrollmentStatusUpdateResult
{
    /// <summary>
    /// The unique ID of the quest whose enrollment status has changed.
    /// </summary>
    [JsonPropertyName("quest_id")]
    public string QuestId { get; set; }

    /// <summary>
    /// Whether the current user is enrolled in the quest.
    /// </summary>
    [JsonPropertyName("is_enrolled")]
    public bool IsEnrolled { get; set; }

    /// <summary>
    /// The ISO8601 timestamp at which the user enrolled in the quest.
    /// </summary>
    [JsonPropertyName("enrolled_at")]
    public string EnrolledAt { get; set; }
}