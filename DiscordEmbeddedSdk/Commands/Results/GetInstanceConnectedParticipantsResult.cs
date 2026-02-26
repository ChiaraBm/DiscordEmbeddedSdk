using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned when retrieving all participants connected to the Activity instance
/// via <see cref="DiscordSdkService.GetInstanceConnectedParticipantsAsync"/>.
/// </summary>
public class GetInstanceConnectedParticipantsResult
{
    /// <summary>
    /// The array of users currently connected to the Activity instance.
    /// </summary>
    [JsonPropertyName("participants")]
    public User[] Participants { get; set; }
}