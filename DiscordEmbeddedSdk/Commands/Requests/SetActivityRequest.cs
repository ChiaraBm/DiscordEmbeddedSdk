using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Commands.Requests;

/// <summary>
/// Represents the request payload for updating the current user's Rich Presence activity
/// via <see cref="DiscordSdkService.SetActivityAsync(SetActivityRequest)"/>.
/// </summary>
public class SetActivityRequest
{
    /// <summary>
    /// The activity data to display in the Discord client, including details, state, and image assets.
    /// </summary>
    [JsonPropertyName("activity")]
    public Activity Activity { get; set; }
}