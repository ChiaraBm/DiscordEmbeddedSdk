namespace DiscordEmbeddedSdk.Data;

/// <summary>
/// Represents the orientation lock state for an Activity layout mode.
/// Used with <see cref="DiscordSdkService.SetOrientationLockStateAsync"/> to control
/// allowed orientations in standard, PIP, and grid layout modes.
/// </summary>
public enum OrientationLockStateType
{
    /// <summary>An orientation lock state not recognized by this SDK version.</summary>
    Unhandled = -1,

    /// <summary>No orientation lock is applied; the app may rotate freely.</summary>
    Unlocked = 1,

    /// <summary>The app is locked to portrait orientation.</summary>
    Portrait = 2,

    /// <summary>The app is locked to landscape orientation.</summary>
    Landscape = 3
}