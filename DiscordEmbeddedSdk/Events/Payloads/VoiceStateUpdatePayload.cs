using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Payloads;

/// <summary>
/// Represents the payload used when subscribing to the <c>VOICE_STATE_UPDATE</c> event,
/// specifying which voice channel to monitor for user voice state changes.
/// </summary>
public class VoiceStateUpdatePayload
{
    /// <summary>
    /// The ID of the voice channel to monitor for voice state changes.
    /// </summary>
    [JsonPropertyName("channel_id")]
    public string ChannelId { get; set; }
}