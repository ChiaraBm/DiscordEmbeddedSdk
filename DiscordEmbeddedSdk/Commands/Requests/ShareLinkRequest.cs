using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Requests;

/// <summary>
/// Represents the request payload for presenting the share link modal
/// via <see cref="DiscordSdkService.ShareLinkAsync(ShareLinkRequest)"/>.
/// </summary>
public class ShareLinkRequest
{
    /// <summary>
    /// The message to display alongside the shared link.
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; }

    /// <summary>
    /// An optional custom identifier attached to the shared link as a query parameter,
    /// or <c>null</c> if no custom ID is needed.
    /// </summary>
    [JsonPropertyName("custom_id")]
    public string? CustomId { get; set; }
}