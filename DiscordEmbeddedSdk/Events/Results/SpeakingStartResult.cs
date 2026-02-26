using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>SPEAKING_START</c> event fires,
/// indicating that a user has begun speaking in a subscribed voice channel or lobby.
/// Requires the <c>rpc.voice.read</c> scope.
/// </summary>
public class SpeakingStartResult
{
    /// <summary>
    /// The ID of the voice channel in which the user started speaking.
    /// </summary>
    [JsonPropertyName("channel_id")]
    public string ChannelId { get; set; }

    /// <summary>
    /// The ID of the user who started speaking.
    /// </summary>
    [JsonPropertyName("user_id")]
    public string UserId { get; set; }

    /// <summary>
    /// The ID of the lobby in which the user started speaking.
    /// </summary>
    [JsonPropertyName("lobby_id")]
    public string LobbyId { get; set; }
}