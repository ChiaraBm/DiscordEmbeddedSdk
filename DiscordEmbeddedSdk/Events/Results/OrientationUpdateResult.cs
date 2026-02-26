using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>ORIENTATION_UPDATE</c> event fires,
/// containing the updated screen orientation of the device.
/// </summary>
public class OrientationUpdateResult
{
    /// <summary>
    /// The current screen orientation. Prefer this over <see cref="Orientation"/>.
    /// </summary>
    [JsonPropertyName("screen_orientation")]
    public int ScreenOrientation { get; set; }

    /// <summary>
    /// The current orientation.
    /// </summary>
    /// <remarks>Deprecated — use <see cref="ScreenOrientation"/> instead.</remarks>
    [Obsolete($"Deprecated — use {nameof(ScreenOrientation)} instead.")]
    [JsonPropertyName("orientation")]
    public int Orientation { get; set; }
}
