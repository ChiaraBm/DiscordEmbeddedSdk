using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Requests;

/// <summary>
/// Represents the request payload for presenting the share moment dialog
/// via <see cref="DiscordSdkService.OpenShareMomentDialogAsync(OpenShareMomentDialogRequest)"/>.
/// </summary>
public class OpenShareMomentDialogRequest
{
    /// <summary>
    /// The Discord CDN URL of the media to share to a channel or direct message.
    /// </summary>
    [JsonPropertyName("mediaUrl")]
    public string MediaUrl { get; set; }
}