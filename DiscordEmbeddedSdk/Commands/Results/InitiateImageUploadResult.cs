using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned after the user completes the image upload flow
/// via <see cref="DiscordSdkService.InitiateImageUploadAsync"/>.
/// </summary>
public class InitiateImageUploadResult
{
    /// <summary>
    /// The Discord CDN URL of the successfully uploaded image.
    /// </summary>
    [JsonPropertyName("image_url")]
    public string ImageUrl { get; set; }
}