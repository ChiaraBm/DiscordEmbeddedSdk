using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Commands.Results;

namespace DiscordEmbeddedSdk.Data;

/// <summary>
/// Represents the voice state of a user in a Discord voice channel, returned as part of <see cref="GetChannelResult"/>.
/// </summary>
public class UserVoiceState
{
    /// <summary>
    /// Whether the user is muted (either server-muted or self-muted).
    /// </summary>
    [JsonPropertyName("mute")]
    public bool Mute { get; set; }

    /// <summary>
    /// The user's guild nickname, or their username if no nickname is set.
    /// </summary>
    [JsonPropertyName("nick")]
    public string Nick { get; set; }

    /// <summary>
    /// The user this voice state belongs to.
    /// </summary>
    [JsonPropertyName("user")]
    public User User { get; set; }

    /// <summary>
    /// The detailed voice state of the user, including mute, deaf, and suppress flags.
    /// </summary>
    [JsonPropertyName("voice_state")]
    public VoiceState VoiceState { get; set; }

    /// <summary>
    /// The output volume of the user, between <c>0</c> and <c>200</c>.
    /// </summary>
    [JsonPropertyName("volume")]
    public double Volume { get; set; }
}