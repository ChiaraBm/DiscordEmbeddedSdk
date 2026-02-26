using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>SPEAKING_STOP</c> event fires,
/// indicating that a user has stopped speaking in a subscribed voice channel or lobby.
/// Requires the <c>rpc.voice.read</c> scope.
/// </summary>
public class SpeakingStopResult
{
    /// <summary>
    /// The ID of the lobby in which the user stopped speaking, or <c>null</c> if the event originated from a channel.
    /// </summary>
    [JsonPropertyName("lobby_id")]
    public string? LobbyId { get; set; }

    /// <summary>
    /// The ID of the voice channel in which the user stopped speaking, or <c>null</c> if the event originated from a lobby.
    /// </summary>
    [JsonPropertyName("channel_id")]
    public string? ChannelId { get; set; }

    /// <summary>
    /// The ID of the user who stopped speaking.
    /// </summary>
    [JsonPropertyName("user_id")]
    public string UserId { get; set; }
}