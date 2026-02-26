using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>ACTIVITY_INSTANCE_PARTICIPANTS_UPDATE</c> event fires,
/// containing the updated list of participants connected to the Activity instance.
/// </summary>
public class ActivityInstanceParticipantsUpdateResult
{
    /// <summary>
    /// The current list of users connected to the Activity instance.
    /// </summary>
    [JsonPropertyName("participants")]
    public List<User> Participants { get; set; } = [];
}