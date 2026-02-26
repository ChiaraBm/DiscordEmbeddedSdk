using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>CURRENT_USER_UPDATE</c> event fires,
/// containing the updated state of the current user's profile.
/// Requires the <c>identify</c> scope.
/// </summary>
public class CurrentUserUpdateResult
{
    /// <summary>
    /// The unique ID of the user.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; }

    /// <summary>
    /// The user's username.
    /// </summary>
    [JsonPropertyName("username")]
    public string Username { get; set; }

    /// <summary>
    /// The user's four-digit discriminator tag. Will be <c>"0"</c> for users who have migrated to the new username system.
    /// </summary>
    [JsonPropertyName("discriminator")]
    public string Discriminator { get; set; }

    /// <summary>
    /// The user's avatar hash, or <c>null</c> if no avatar is set. Can be used to construct the avatar URL via the Discord CDN.
    /// </summary>
    [JsonPropertyName("avatar")]
    public string? Avatar { get; set; }

    /// <summary>
    /// Whether this user is a bot account.
    /// </summary>
    [JsonPropertyName("bot")]
    public bool Bot { get; set; }

    /// <summary>
    /// A bitfield of public user flags representing badges and other properties on the user's account (e.g. Discord Staff, Early Supporter).
    /// </summary>
    [JsonPropertyName("flags")]
    public int Flags { get; set; }

    /// <summary>
    /// The type of Nitro subscription the user has, or <c>null</c> if not available.
    /// <c>0</c> for none, <c>1</c> for Nitro Classic, <c>2</c> for Nitro, <c>3</c> for Nitro Basic.
    /// </summary>
    [JsonPropertyName("premium_type")]
    public int? PremiumType { get; set; }
}
