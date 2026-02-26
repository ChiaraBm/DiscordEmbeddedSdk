using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Commands.Requests;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned when retrieving information about a channel
/// via <see cref="DiscordSdkService.GetChannelAsync(GetChannelRequest)"/>.
/// </summary>
public class GetChannelResult
{
    /// <summary>
    /// The unique ID of the channel.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; }

    /// <summary>
    /// The type of the channel (e.g. guild text, guild voice, DM).
    /// </summary>
    [JsonPropertyName("type")]
    public ChannelType Type { get; set; }

    /// <summary>
    /// The ID of the guild this channel belongs to, or <c>null</c> if the channel is a DM or group DM.
    /// </summary>
    [JsonPropertyName("guild_id")]
    public string? GuildId { get; set; }

    /// <summary>
    /// The name of the channel, or <c>null</c> if not available.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The topic of the channel, or <c>null</c> if no topic is set.
    /// </summary>
    [JsonPropertyName("topic")]
    public string? Topic { get; set; }

    /// <summary>
    /// The bitrate of the voice channel in bits per second, or <c>null</c> if not a voice channel.
    /// </summary>
    [JsonPropertyName("bitrate")]
    public int? Bitrate { get; set; }

    /// <summary>
    /// The maximum number of users allowed in the voice channel, or <c>null</c> if there is no limit or not a voice channel.
    /// </summary>
    [JsonPropertyName("user_limit")]
    public int? UserLimit { get; set; }

    /// <summary>
    /// The sorting position of the channel within the guild, or <c>null</c> if not applicable.
    /// </summary>
    [JsonPropertyName("position")]
    public int? Position { get; set; }

    /// <summary>
    /// The list of voice states for users currently connected to the channel.
    /// Will be empty if the channel is not a voice channel or no users are connected.
    /// </summary>
    [JsonPropertyName("voice_states")]
    public List<UserVoiceState> VoiceStates { get; set; }
}