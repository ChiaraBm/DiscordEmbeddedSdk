using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Data;

/// <summary>
/// Represents a Discord Rich Presence activity displayed in the Discord client.
/// Used with <see cref="DiscordSdkService.SetActivityAsync(Activity)"/> to update the current user's activity status.
/// </summary>
public class Activity
{
    /// <summary>
    /// The type of activity. For embedded apps this should be <c>0</c> (Playing).
    /// </summary>
    [JsonPropertyName("type")] public int Type { get; set; }

    /// <summary>
    /// The secondary line of text shown in the Rich Presence display (e.g. <c>"In a match"</c>).
    /// </summary>
    [JsonPropertyName("state")] public string State { get; set; }

    /// <summary>
    /// The primary line of text shown in the Rich Presence display (e.g. <c>"In the lobby"</c>).
    /// </summary>
    [JsonPropertyName("details")] public string Details { get; set; }

    /// <summary>
    /// Images and hover text displayed alongside the Rich Presence activity.
    /// </summary>
    [JsonPropertyName("assets")] public ActivityAssets Assets { get; set; }
}

/// <summary>
/// Represents the image assets displayed in a Discord Rich Presence activity.
/// </summary>
public class ActivityAssets
{
    /// <summary>
    /// The key or URL of the large image to display in the Rich Presence panel.
    /// </summary>
    [JsonPropertyName("large_image")] public string LargeImage { get; set; }

    /// <summary>
    /// The tooltip text shown when hovering over the large image.
    /// </summary>
    [JsonPropertyName("large_text")] public string LargeText { get; set; }

    /// <summary>
    /// The key or URL of the small image overlaid on the large image in the Rich Presence panel.
    /// </summary>
    [JsonPropertyName("small_image")] public string SmallImage { get; set; }

    /// <summary>
    /// The tooltip text shown when hovering over the small image.
    /// </summary>
    [JsonPropertyName("small_text")] public string SmallText { get; set; }
}