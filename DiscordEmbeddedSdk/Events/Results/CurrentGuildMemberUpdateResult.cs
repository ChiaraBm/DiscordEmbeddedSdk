using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>CURRENT_GUILD_MEMBER_UPDATE</c> event fires,
/// containing the updated guild member data for the current user.
/// Requires the <c>identify</c> and <c>guilds.members.read</c> scopes.
/// </summary>
public class CurrentGuildMemberUpdateResult
{
    /// <summary>
    /// The user object for this guild member, or <c>null</c> if not provided.
    /// </summary>
    [JsonPropertyName("user")]
    public User? User { get; set; }

    /// <summary>
    /// The user's guild nickname, or <c>null</c> if no nickname is set.
    /// </summary>
    [JsonPropertyName("nick")]
    public string? Nick { get; set; }

    /// <summary>
    /// The guild-specific avatar hash of the member, or <c>null</c> if no guild avatar is set.
    /// </summary>
    [JsonPropertyName("avatar")]
    public string? Avatar { get; set; }

    /// <summary>
    /// The list of role IDs assigned to this guild member.
    /// </summary>
    [JsonPropertyName("roles")]
    public List<string> Roles { get; set; } = [];

    /// <summary>
    /// The ISO8601 timestamp of when the user joined the guild.
    /// </summary>
    [JsonPropertyName("joined_at")]
    public string JoinedAt { get; set; }

    /// <summary>
    /// The ISO8601 timestamp of when the user started boosting the guild, or <c>null</c> if they are not boosting.
    /// </summary>
    [JsonPropertyName("premium_since")]
    public string? PremiumSince { get; set; }

    /// <summary>
    /// Whether the member has been server-deafened by a guild moderator.
    /// </summary>
    [JsonPropertyName("deaf")]
    public bool Deaf { get; set; }

    /// <summary>
    /// Whether the member has been server-muted by a guild moderator.
    /// </summary>
    [JsonPropertyName("mute")]
    public bool Mute { get; set; }

    /// <summary>
    /// Whether the member has not yet passed the guild's membership screening, or <c>null</c> if not applicable.
    /// </summary>
    [JsonPropertyName("pending")]
    public bool? Pending { get; set; }

    /// <summary>
    /// The ISO8601 timestamp until which the member is timed out and cannot interact with the guild,
    /// or <c>null</c> if the member is not timed out.
    /// </summary>
    [JsonPropertyName("communication_disabled_until")]
    public string? CommunicationDisabledUntil { get; set; }
}