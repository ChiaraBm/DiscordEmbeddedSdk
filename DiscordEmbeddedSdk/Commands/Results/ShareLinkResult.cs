using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Commands.Requests;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned after presenting the share link modal
/// via <see cref="DiscordSdkService.ShareLinkAsync(ShareLinkRequest)"/>.
/// </summary>
public class ShareLinkResult
{
    /// <summary>
    /// Whether the user successfully shared the link. <c>false</c> if the user dismissed the modal without sharing.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }
}