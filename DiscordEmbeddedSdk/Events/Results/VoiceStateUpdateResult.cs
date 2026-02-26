using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>VOICE_STATE_UPDATE</c> event fires,
/// containing the updated voice state of a user in a subscribed voice channel.
/// Requires the <c>rpc.voice.read</c> scope.
/// </summary>
public class VoiceStateUpdateResult
{
    /// <summary>
    /// Whether the user is server-muted by a guild moderator.
    /// </summary>
    [JsonPropertyName("mute")]
    public bool Mute { get; set; }

    /// <summary>
    /// Whether the user is server-deafened by a guild moderator.
    /// </summary>
    [JsonPropertyName("deaf")]
    public bool Deaf { get; set; }

    /// <summary>
    /// Whether the user has muted themselves locally.
    /// </summary>
    [JsonPropertyName("self_mute")]
    public bool SelfMute { get; set; }

    /// <summary>
    /// Whether the user has deafened themselves locally.
    /// </summary>
    [JsonPropertyName("self_deaf")]
    public bool SelfDeaf { get; set; }

    /// <summary>
    /// Whether the user is suppressed in a stage channel (i.e. is an audience member rather than a speaker).
    /// </summary>
    [JsonPropertyName("suppress")]
    public bool Suppress { get; set; }

    /// <summary>
    /// The user's guild nickname, or <c>null</c> if no nickname is set.
    /// </summary>
    [JsonPropertyName("nick")]
    public string? Nick { get; set; }

    /// <summary>
    /// The user whose voice state changed, or <c>null</c> if not provided.
    /// </summary>
    [JsonPropertyName("user")]
    public User? User { get; set; }

    /// <summary>
    /// The full voice state of the user including mute, deaf, and suppress flags, or <c>null</c> if not provided.
    /// </summary>
    [JsonPropertyName("voice_state")]
    public VoiceState? VoiceState { get; set; }

    /// <summary>
    /// The output volume of the user, between <c>0</c> and <c>200</c>.
    /// </summary>
    [JsonPropertyName("volume")]
    public double Volume { get; set; }
}