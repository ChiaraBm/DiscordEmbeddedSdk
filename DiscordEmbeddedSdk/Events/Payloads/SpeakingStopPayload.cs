using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Payloads;

/// <summary>
/// Represents the payload used when subscribing to the <c>SPEAKING_STOP</c> event,
/// specifying which channel or lobby to monitor for users stopping speaking.
/// </summary>
public class SpeakingStopPayload
{
    /// <summary>
    /// The ID of the lobby to monitor for speaking stop events, or <c>null</c> if subscribing by channel instead.
    /// </summary>
    [JsonPropertyName("lobby_id")]
    public string? LobbyId { get; set; }

    /// <summary>
    /// The ID of the voice channel to monitor for speaking stop events, or <c>null</c> if subscribing by lobby instead.
    /// </summary>
    [JsonPropertyName("channel_id")]
    public string? ChannelId { get; set; }
}