using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned after presenting the hardware acceleration dialog
/// via <see cref="DiscordSdkService.EncourageHardwareAccelerationAsync"/>.
/// </summary>
public class EncourageHardwareAccelerationResult
{
    /// <summary>
    /// Whether hardware acceleration is enabled following the user's interaction with the dialog.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }
}