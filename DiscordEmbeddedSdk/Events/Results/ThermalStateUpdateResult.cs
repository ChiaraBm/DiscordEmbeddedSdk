using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>THERMAL_STATE_UPDATE</c> event fires,
/// containing the updated thermal state of the user's Android or iOS device.
/// </summary>
public class ThermalStateUpdateResult
{
    /// <summary>
    /// The current thermal state of the device.
    /// </summary>
    [JsonPropertyName("thermal_state")]
    public int ThermalState { get; set; }
}