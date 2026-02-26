using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Commands.Requests;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned after attempting to open an external link
/// via <see cref="DiscordSdkService.OpenExternalLinkAsync(OpenExternalLinkRequest)"/>.
/// </summary>
public class OpenExternalLinkResult
{
    /// <summary>
    /// Whether the external link was successfully opened.
    /// Note: this value may be <c>null</c> on Discord clients prior to December 2024 that do not report the result.
    /// </summary>
    [JsonPropertyName("opened")]
    public bool Opened { get; set; }
}