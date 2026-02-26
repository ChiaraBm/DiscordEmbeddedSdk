using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>ACTIVITY_JOIN</c> event fires,
/// containing the details needed to join the Activity instance.
/// </summary>
public class ActivityJoinResult
{
    /// <summary>
    /// The ID of the application the user is joining.
    /// </summary>
    [JsonPropertyName("applicationId")]
    public string ApplicationId { get; set; }

    /// <summary>
    /// The unique join secret used to connect the user to the correct Activity instance.
    /// </summary>
    [JsonPropertyName("secret")]
    public string Secret { get; set; }
}