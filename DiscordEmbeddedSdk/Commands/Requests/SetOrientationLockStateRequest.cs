using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Commands.Requests;

/// <summary>
/// Represents the request payload for locking the application to specific orientations
/// across each supported layout mode via <see cref="DiscordSdkService.SetOrientationLockStateAsync"/>.
/// Only supported on iOS and Android.
/// </summary>
public class SetOrientationLockStateRequest
{
    /// <summary>
    /// The orientation lock state for the standard focused layout mode.
    /// </summary>
    [JsonPropertyName("lock_state")]
    public OrientationLockStateType LockState { get; set; }

    /// <summary>
    /// The orientation lock state for the Picture-in-Picture (PIP) layout mode.
    /// </summary>
    [JsonPropertyName("picture_in_picture_lock_state")]
    public OrientationLockStateType PictureInPictureLockState { get; set; }

    /// <summary>
    /// The orientation lock state for the grid layout mode.
    /// </summary>
    [JsonPropertyName("grid_lock_state")]
    public OrientationLockStateType GridLockState { get; set; }
}