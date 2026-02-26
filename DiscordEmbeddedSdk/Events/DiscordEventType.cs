namespace DiscordEmbeddedSdk.Events;

/// <summary>
/// Identifies the type of event received from or sent to the Discord Embedded App SDK.
/// Used with <see cref="DiscordSdkService.SubscribeAsync(DiscordEventType, object?)"/> to subscribe to specific events
/// </summary>
public enum DiscordEventType
{
    /// <summary>
    /// Non-subscription event sent immediately after connecting. Contains server information.
    /// </summary>
    Ready,

    /// <summary>
    /// Non-subscription event sent when there is an error, including command responses.
    /// </summary>
    Error,

    /// <summary>
    /// Sent when a user's voice state changes in a subscribed voice channel (mute, volume, etc.).
    /// </summary>
    VoiceStateUpdate,

    /// <summary>
    /// Sent when a user in a subscribed voice channel speaks.
    /// </summary>
    SpeakingStart,

    /// <summary>
    /// Sent when a user in a subscribed voice channel stops speaking.
    /// </summary>
    SpeakingStop,

    /// <summary>
    /// Received when a user changes the layout mode in the Discord client.
    /// </summary>
    ActivityLayoutModeUpdate,

    /// <summary>
    /// Received when screen orientation changes.
    /// </summary>
    OrientationUpdate,

    /// <summary>
    /// Received when the current user object changes.
    /// </summary>
    CurrentUserUpdate,

    /// <summary>
    /// Received when the current guild member object changes.
    /// </summary>
    CurrentGuildMemberUpdate,

    /// <summary>
    /// Received when Android or iOS thermal states are surfaced to the Discord app.
    /// </summary>
    ThermalStateUpdate,

    /// <summary>
    /// Received when the number of activity instance participants changes.
    /// </summary>
    ActivityInstanceParticipantsUpdate,

    /// <summary>
    /// Received when a relationship of the current user is updated.
    /// </summary>
    RelationshipUpdate,

    /// <summary>
    /// Received when an entitlement is created for a SKU.
    /// </summary>
    EntitlementCreate,

    /// <summary>
    /// Received when the current user joins an activity.
    /// </summary>
    ActivityJoin,

    /// <summary>
    /// Received when a quest enrollment status is updated.
    /// </summary>
    QuestEnrollmentStatusUpdate
}

internal static class DiscordEventTypeExtensions
{
    public static DiscordEventType ToSdkEvent(string value) => value switch
    {
        "READY" => DiscordEventType.Ready,
        "ERROR" => DiscordEventType.Error,
        "VOICE_STATE_UPDATE" => DiscordEventType.VoiceStateUpdate,
        "SPEAKING_START" => DiscordEventType.SpeakingStart,
        "SPEAKING_STOP" => DiscordEventType.SpeakingStop,
        "ACTIVITY_LAYOUT_MODE_UPDATE" => DiscordEventType.ActivityLayoutModeUpdate,
        "ORIENTATION_UPDATE" => DiscordEventType.OrientationUpdate,
        "CURRENT_USER_UPDATE" => DiscordEventType.CurrentUserUpdate,
        "CURRENT_GUILD_MEMBER_UPDATE" => DiscordEventType.CurrentGuildMemberUpdate,
        "THERMAL_STATE_UPDATE" => DiscordEventType.ThermalStateUpdate,
        "ACTIVITY_INSTANCE_PARTICIPANTS_UPDATE" => DiscordEventType.ActivityInstanceParticipantsUpdate,
        "RELATIONSHIP_UPDATE" => DiscordEventType.RelationshipUpdate,
        "ENTITLEMENT_CREATE" => DiscordEventType.EntitlementCreate,
        "ACTIVITY_JOIN" => DiscordEventType.ActivityJoin,
        "QUEST_ENROLLMENT_STATUS_UPDATE" => DiscordEventType.QuestEnrollmentStatusUpdate,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown Discord event type.")
    };

    public static string ToStringValue(this DiscordEventType value) => value switch
    {
        DiscordEventType.Ready => "READY",
        DiscordEventType.Error => "ERROR",
        DiscordEventType.VoiceStateUpdate => "VOICE_STATE_UPDATE",
        DiscordEventType.SpeakingStart => "SPEAKING_START",
        DiscordEventType.SpeakingStop => "SPEAKING_STOP",
        DiscordEventType.ActivityLayoutModeUpdate => "ACTIVITY_LAYOUT_MODE_UPDATE",
        DiscordEventType.OrientationUpdate => "ORIENTATION_UPDATE",
        DiscordEventType.CurrentUserUpdate => "CURRENT_USER_UPDATE",
        DiscordEventType.CurrentGuildMemberUpdate => "CURRENT_GUILD_MEMBER_UPDATE",
        DiscordEventType.ThermalStateUpdate => "THERMAL_STATE_UPDATE",
        DiscordEventType.ActivityInstanceParticipantsUpdate => "ACTIVITY_INSTANCE_PARTICIPANTS_UPDATE",
        DiscordEventType.RelationshipUpdate => "RELATIONSHIP_UPDATE",
        DiscordEventType.EntitlementCreate => "ENTITLEMENT_CREATE",
        DiscordEventType.ActivityJoin => "ACTIVITY_JOIN",
        DiscordEventType.QuestEnrollmentStatusUpdate => "QUEST_ENROLLMENT_STATUS_UPDATE",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown Discord event type.")
    };
}