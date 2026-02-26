using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned when retrieving supported platform behaviors for the current Discord client
/// via <see cref="DiscordSdkService.GetPlatformBehaviorsAsync"/>.
/// </summary>
public class GetPlatformBehaviorsResult
{
    /// <summary>
    /// Whether the iOS keyboard resizes the application view when it appears,
    /// or <c>null</c> if not running on iOS or the behavior is not reported by the client.
    /// </summary>
    [JsonPropertyName("iosKeyboardResizesView")]
    public bool? IosKeyboardResizesView { get; set; }
}