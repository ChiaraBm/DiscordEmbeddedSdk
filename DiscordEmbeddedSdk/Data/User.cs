using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Commands.Results;

namespace DiscordEmbeddedSdk.Data;

/// <summary>
/// Represents a Discord user, returned as part of various SDK responses such as
/// <see cref="AuthenticateResult"/> and <see cref="GetInstanceConnectedParticipantsResult"/>.
/// </summary>
public class User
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
    /// The user's display name, or <c>null</c> if not set. Takes precedence over <see cref="Username"/> in the Discord UI.
    /// </summary>
    [JsonPropertyName("global_name")]
    public string? GlobalName { get; set; }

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
    /// The type of Nitro subscription the user has. <c>0</c> for none, <c>1</c> for Nitro Classic, <c>2</c> for Nitro, <c>3</c> for Nitro Basic.
    /// </summary>
    [JsonPropertyName("premium_type")]
    public int PremiumType { get; set; }
}