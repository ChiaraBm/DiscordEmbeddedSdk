using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned when retrieving the current user's permissions in the connected channel
/// via <see cref="DiscordSdkService.GetChannelPermissionsAsync"/>.
/// Requires the <c>guilds.members.read</c> scope.
/// </summary>
public class GetChannelPermissionsResult
{
    /// <summary>
    /// A bitfield string representing the current user's permissions in the connected channel.
    /// </summary>
    [JsonPropertyName("permissions")]
    public string Permissions { get; set; }
}