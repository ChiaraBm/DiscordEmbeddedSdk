using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Payloads;

/// <summary>
/// Represents the payload used when subscribing to the <c>CURRENT_GUILD_MEMBER_UPDATE</c> event,
/// specifying which guild to monitor for member updates.
/// </summary>
public class CurrentGuildMemberUpdatePayload
{
    /// <summary>
    /// The ID of the guild to monitor for current guild member changes.
    /// </summary>
    [JsonPropertyName("guild_id")]
    public string GuildId { get; set; }
}