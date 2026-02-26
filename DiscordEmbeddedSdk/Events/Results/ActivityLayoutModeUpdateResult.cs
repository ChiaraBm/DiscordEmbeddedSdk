using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>ACTIVITY_LAYOUT_MODE_UPDATE</c> event fires,
/// containing the updated layout mode of the Discord Activity panel.
/// </summary>
public class ActivityLayoutModeUpdateResult
{
    /// <summary>
    /// The current layout mode of the Discord Activity panel.
    /// </summary>
    [JsonPropertyName("layout_mode")]
    public int LayoutMode { get; set; }
}