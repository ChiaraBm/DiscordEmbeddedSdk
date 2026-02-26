using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Commands.Requests;
using DiscordEmbeddedSdk.Commands.Results;
using DiscordEmbeddedSdk.Data;
using DiscordEmbeddedSdk.Events.Payloads;
using DiscordEmbeddedSdk.Events.Results;

namespace DiscordEmbeddedSdk;

// Data
[JsonSerializable(typeof(Activity))]
[JsonSerializable(typeof(ActivityAssets))]
[JsonSerializable(typeof(ChannelType))]
[JsonSerializable(typeof(Entitlement))]
[JsonSerializable(typeof(OrientationLockStateType))]
[JsonSerializable(typeof(RpcCloseCode))]
[JsonSerializable(typeof(User))]
[JsonSerializable(typeof(UserVoiceState))]
[JsonSerializable(typeof(VoiceState))]

// Request
[JsonSerializable(typeof(AuthenticateRequest))]
[JsonSerializable(typeof(AuthorizeRequest))]
[JsonSerializable(typeof(GetChannelRequest))]
[JsonSerializable(typeof(OpenExternalLinkRequest))]
[JsonSerializable(typeof(OpenShareMomentDialogRequest))]
[JsonSerializable(typeof(SetActivityRequest))]
[JsonSerializable(typeof(SetConfigRequest))]
[JsonSerializable(typeof(SetOrientationLockStateRequest))]
[JsonSerializable(typeof(ShareLinkRequest))]

// Responses
[JsonSerializable(typeof(AuthenticateResult))]
[JsonSerializable(typeof(AuthorizeResult))]
[JsonSerializable(typeof(EncourageHardwareAccelerationResult))]
[JsonSerializable(typeof(GetChannelPermissionsResult))]
[JsonSerializable(typeof(GetChannelResult))]
[JsonSerializable(typeof(GetEntitlementsResult))]
[JsonSerializable(typeof(GetInstanceConnectedParticipantsResult))]
[JsonSerializable(typeof(GetPlatformBehaviorsResult))]
[JsonSerializable(typeof(InitiateImageUploadResult))]
[JsonSerializable(typeof(OpenExternalLinkResult))]
[JsonSerializable(typeof(SetConfigResult))]
[JsonSerializable(typeof(ShareLinkResult))]
[JsonSerializable(typeof(UserSettingsGetLocaleResult))]

// Events
[JsonSerializable(typeof(ActivityInstanceParticipantsUpdateResult))]
[JsonSerializable(typeof(ActivityJoinResult))]
[JsonSerializable(typeof(ActivityLayoutModeUpdateResult))]
[JsonSerializable(typeof(CurrentGuildMemberUpdateResult))]
[JsonSerializable(typeof(CurrentUserUpdateResult))]
[JsonSerializable(typeof(EntitlementCreateResult))]
[JsonSerializable(typeof(ErrorResult))]
[JsonSerializable(typeof(OrientationUpdateResult))]
[JsonSerializable(typeof(QuestEnrollmentStatusUpdateResult))]
[JsonSerializable(typeof(ReadyResult))]
[JsonSerializable(typeof(RelationshipUpdateResult))]
[JsonSerializable(typeof(SpeakingStartResult))]
[JsonSerializable(typeof(SpeakingStopResult))]
[JsonSerializable(typeof(ThermalStateUpdateResult))]
[JsonSerializable(typeof(VoiceStateUpdateResult))]

// Payloads
[JsonSerializable(typeof(CurrentGuildMemberUpdatePayload))]
[JsonSerializable(typeof(SpeakingStartPayload))]
[JsonSerializable(typeof(SpeakingStopPayload))]
[JsonSerializable(typeof(VoiceStateUpdatePayload))]
internal partial class SerializationContext : JsonSerializerContext
{

}