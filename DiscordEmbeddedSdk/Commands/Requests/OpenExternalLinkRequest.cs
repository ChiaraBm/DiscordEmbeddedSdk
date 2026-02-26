using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Requests;

/// <summary>
/// Represents the request payload for opening an external link from within the Discord client
/// via <see cref="DiscordSdkService.OpenExternalLinkAsync(OpenExternalLinkRequest)"/>.
/// </summary>
public class OpenExternalLinkRequest
{
    /// <summary>
    /// The external URL to open in the user's default browser.
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; set; }
}