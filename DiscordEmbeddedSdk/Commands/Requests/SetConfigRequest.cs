using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Requests;

/// <summary>
/// Represents the request payload for configuring the Picture-in-Picture (PIP) window
/// via <see cref="DiscordSdkService.SetConfigAsync"/>.
/// </summary>
public class SetConfigRequest
{
    /// <summary>
    /// Whether the Picture-in-Picture (PIP) window should be interactive.
    /// When <c>true</c>, users can interact with the PIP window; when <c>false</c> it is passive.
    /// </summary>
    [JsonPropertyName("use_interactive_pip")]
    public bool UseInteractivePip { get; set; }
}