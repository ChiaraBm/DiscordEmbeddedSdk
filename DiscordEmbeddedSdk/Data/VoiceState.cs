using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Events.Results;

namespace DiscordEmbeddedSdk.Data;

/// <summary>
/// Represents the full voice state of a user in a Discord voice channel.
/// Returned as part of <see cref="UserVoiceState"/> and <see cref="VoiceStateUpdateResult"/>.
/// </summary>
public class VoiceState
{
    /// <summary>
    /// The ID of the guild this voice state is for, or <c>null</c> if the user is in a DM voice call.
    /// </summary>
    [JsonPropertyName("guild_id")]
    public string? GuildId { get; set; }

    /// <summary>
    /// The ID of the channel the user is connected to, or <c>null</c> if the user is not in a channel.
    /// </summary>
    [JsonPropertyName("channel_id")]
    public string? ChannelId { get; set; }

    /// <summary>
    /// The ID of the user this voice state belongs to.
    /// </summary>
    [JsonPropertyName("user_id")]
    public string UserId { get; set; }

    /// <summary>
    /// The session ID for this voice state.
    /// </summary>
    [JsonPropertyName("session_id")]
    public string SessionId { get; set; }

    /// <summary>
    /// Whether the user has been server-deafened by a guild moderator.
    /// </summary>
    [JsonPropertyName("deaf")]
    public bool Deaf { get; set; }

    /// <summary>
    /// Whether the user has been server-muted by a guild moderator.
    /// </summary>
    [JsonPropertyName("mute")]
    public bool Mute { get; set; }

    /// <summary>
    /// Whether the user has deafened themselves locally.
    /// </summary>
    [JsonPropertyName("self_deaf")]
    public bool SelfDeaf { get; set; }

    /// <summary>
    /// Whether the user has muted themselves locally.
    /// </summary>
    [JsonPropertyName("self_mute")]
    public bool SelfMute { get; set; }

    /// <summary>
    /// Whether the user is currently streaming via Go Live, or <c>null</c> if not applicable.
    /// </summary>
    [JsonPropertyName("self_stream")]
    public bool? SelfStream { get; set; }

    /// <summary>
    /// Whether the user has their camera enabled.
    /// </summary>
    [JsonPropertyName("self_video")]
    public bool SelfVideo { get; set; }

    /// <summary>
    /// Whether the user is suppressed in a stage channel (i.e. is an audience member rather than a speaker).
    /// </summary>
    [JsonPropertyName("suppress")]
    public bool Suppress { get; set; }

    /// <summary>
    /// The ISO8601 timestamp at which the user requested to speak in a stage channel, or <c>null</c> if no request is pending.
    /// </summary>
    [JsonPropertyName("request_to_speak_timestamp")]
    public string? RequestToSpeakTimestamp { get; set; }
}