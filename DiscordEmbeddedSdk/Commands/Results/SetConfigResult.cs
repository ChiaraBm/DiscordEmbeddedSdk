using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned after updating the Picture-in-Picture (PIP) configuration
/// via <see cref="DiscordSdkService.SetConfigAsync"/>.
/// </summary>
public class SetConfigResult
{
    /// <summary>
    /// The updated state of whether the Picture-in-Picture (PIP) window is interactive,
    /// confirming the value that was set in the request.
    /// </summary>
    [JsonPropertyName("use_interactive_pip")]
    public bool UseInteractivePip { get; set; }
}