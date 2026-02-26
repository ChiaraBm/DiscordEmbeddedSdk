using System.Text.Json;
using DiscordEmbeddedSdk.Events;
using DiscordEmbeddedSdk.Events.Payloads;
using DiscordEmbeddedSdk.Events.Results;
using Microsoft.JSInterop;

namespace DiscordEmbeddedSdk;

public partial class DiscordSdkService
{
    // Handlers

    /// <summary>
    /// Raised when the SDK has successfully connected to the Discord client.
    /// This is a non-subscription event sent immediately after connecting and contains server configuration info.
    /// </summary>
    public event Func<ReadyResult, Task>? OnReady;

    /// <summary>
    /// Raised when an error occurs, including errors in command responses.
    /// This is a non-subscription event containing an error code and message.
    /// </summary>
    public event Func<ErrorResult, Task>? OnError;

    /// <summary>
    /// Raised when a user's voice state changes in a subscribed voice channel (e.g. mute, deafen, volume).
    /// Requires subscription via <see cref="SubscribeVoiceStateUpdateAsync(string)"/> and the <c>rpc.voice.read</c> scope.
    /// </summary>
    public event Func<VoiceStateUpdateResult, Task>? OnVoiceStateUpdate;

    /// <summary>
    /// Raised when a user in a subscribed voice channel begins speaking.
    /// Requires subscription via <see cref="SubscribeSpeakingStartAsync(string, string)"/> and the <c>rpc.voice.read</c> scope.
    /// </summary>
    public event Func<SpeakingStartResult, Task>? OnSpeakingStart;

    /// <summary>
    /// Raised when a user in a subscribed voice channel stops speaking.
    /// Requires subscription via <see cref="SubscribeSpeakingStopAsync(string, string)"/> and the <c>rpc.voice.read</c> scope.
    /// </summary>
    public event Func<SpeakingStopResult, Task>? OnSpeakingStop;

    /// <summary>
    /// Raised when the user changes the layout mode in the Discord client (e.g. focused, PIP, or grid).
    /// Requires subscription via <see cref="SubscribeActivityLayoutModeUpdateAsync"/>.
    /// </summary>
    public event Func<ActivityLayoutModeUpdateResult, Task>? OnActivityLayoutModeUpdate;

    /// <summary>
    /// Raised when the screen orientation changes.
    /// Requires subscription via <see cref="SubscribeOrientationUpdateAsync"/>.
    /// </summary>
    public event Func<OrientationUpdateResult, Task>? OnOrientationUpdate;

    /// <summary>
    /// Raised when the current user object changes (e.g. username, avatar).
    /// Requires the <c>identify</c> scope and subscription via <see cref="SubscribeCurrentUserUpdateAsync"/>.
    /// </summary>
    public event Func<CurrentUserUpdateResult, Task>? OnCurrentUserUpdate;

    /// <summary>
    /// Raised when the current guild member object changes (e.g. nickname, avatar).
    /// Requires the <c>identify</c> and <c>guilds.members.read</c> scopes and subscription via <see cref="SubscribeCurrentGuildMemberUpdateAsync(string)"/>.
    /// </summary>
    public event Func<CurrentGuildMemberUpdateResult, Task>? OnCurrentGuildMemberUpdate;

    /// <summary>
    /// Raised when the Android or iOS thermal state is surfaced to the Discord mobile app.
    /// Requires subscription via <see cref="SubscribeThermalStateUpdateAsync"/>.
    /// </summary>
    public event Func<ThermalStateUpdateResult, Task>? OnThermalStateUpdate;

    /// <summary>
    /// Raised when the number of participants connected to the Activity instance changes.
    /// Requires subscription via <see cref="SubscribeActivityInstanceParticipantsUpdateAsync"/>.
    /// </summary>
    public event Func<ActivityInstanceParticipantsUpdateResult, Task>? OnActivityInstanceParticipantsUpdate;

    /// <summary>
    /// Raised when a relationship of the current user is updated (e.g. friend request sent/accepted, user blocked).
    /// Requires the <c>relationships.read</c> scope and subscription via <see cref="SubscribeRelationshipUpdateAsync"/>.
    /// </summary>
    public event Func<RelationshipUpdateResult, Task>? OnRelationshipUpdate;

    /// <summary>
    /// Raised when an entitlement is created for a SKU (e.g. after a purchase or subscription).
    /// Requires subscription via <see cref="SubscribeEntitlementCreateAsync"/>.
    /// </summary>
    public event Func<EntitlementCreateResult, Task>? OnEntitlementCreate;

    /// <summary>
    /// Raised when the current user joins an Activity via an invite or the Join button.
    /// Requires subscription via <see cref="SubscribeActivityJoinAsync"/>.
    /// </summary>
    public event Func<ActivityJoinResult, Task>? OnActivityJoin;

    /// <summary>
    /// Raised when the quest enrollment status of the current user is updated.
    /// Requires subscription via <see cref="SubscribeQuestEnrollmentStatusUpdateAsync"/>.
    /// </summary>
    public event Func<QuestEnrollmentStatusUpdateResult, Task>? OnQuestEnrollmentStatusUpdate;

    // Base

    /// <summary>
    /// Subscribes to a Discord SDK event by its raw string key.
    /// </summary>
    /// <param name="key">The raw event name string (e.g. <c>"VOICE_STATE_UPDATE"</c>).</param>
    /// <param name="payload">An optional payload object containing filter parameters for the subscription (e.g. channel ID).</param>
    /// <exception cref="AggregateException">Thrown if <c>SetupAsync</c> has not been called before invoking this method.</exception>
    public async Task SubscribeAsync(string key, object? payload = null)
    {
        if (Module is null)
            throw new AggregateException($"You need to call {nameof(SetupAsync)} before calling any other api method");

        await Module.InvokeVoidAsync("subscribe", args: [DotNetObjectReference.Create(this), key, payload]);
    }

    /// <summary>
    /// Subscribes to a Discord SDK event by its <see cref="DiscordEventType"/> enum value.
    /// </summary>
    /// <param name="eventType">The <see cref="DiscordEventType"/> to subscribe to.</param>
    /// <param name="payload">An optional payload object containing filter parameters for the subscription (e.g. channel ID).</param>
    /// <exception cref="AggregateException">Thrown if <c>SetupAsync</c> has not been called before invoking this method.</exception>
    public async Task SubscribeAsync(DiscordEventType eventType, object? payload = null)
    {
        if (Module is null)
            throw new AggregateException($"You need to call {nameof(SetupAsync)} before calling any other api method");

        await Module.InvokeVoidAsync("subscribe",
            args: [DotNetObjectReference.Create(this), eventType.ToStringValue(), payload]);
    }

    // Subscribe methods

    /// <summary>
    /// Subscribes to the <c>VOICE_STATE_UPDATE</c> event using the provided payload.
    /// Fires <see cref="OnVoiceStateUpdate"/> when a user's voice state changes in the specified channel.
    /// Requires the <c>rpc.voice.read</c> scope.
    /// </summary>
    /// <param name="payload">The payload specifying the channel ID to subscribe to.</param>
    public async Task SubscribeVoiceStateUpdateAsync(VoiceStateUpdatePayload payload)
        => await SubscribeAsync(DiscordEventType.VoiceStateUpdate, payload);

    /// <summary>
    /// Subscribes to the <c>VOICE_STATE_UPDATE</c> event for the specified channel ID.
    /// Fires <see cref="OnVoiceStateUpdate"/> when a user's voice state changes in that channel.
    /// Requires the <c>rpc.voice.read</c> scope.
    /// </summary>
    /// <param name="channelId">The ID of the voice channel to monitor for voice state changes.</param>
    public Task SubscribeVoiceStateUpdateAsync(string channelId)
    {
        return SubscribeVoiceStateUpdateAsync(new VoiceStateUpdatePayload()
        {
            ChannelId = channelId
        });
    }

    /// <summary>
    /// Subscribes to the <c>SPEAKING_START</c> event using the provided payload.
    /// Fires <see cref="OnSpeakingStart"/> when a user begins speaking in the specified channel or lobby.
    /// Requires the <c>rpc.voice.read</c> scope.
    /// </summary>
    /// <param name="payload">The payload specifying the channel ID and/or lobby ID to subscribe to.</param>
    public async Task SubscribeSpeakingStartAsync(SpeakingStartPayload payload)
        => await SubscribeAsync(DiscordEventType.SpeakingStart, payload);

    /// <summary>
    /// Subscribes to the <c>SPEAKING_START</c> event for the specified channel or lobby.
    /// Fires <see cref="OnSpeakingStart"/> when a user begins speaking.
    /// Requires the <c>rpc.voice.read</c> scope.
    /// </summary>
    /// <param name="lobbyId">The optional lobby ID to monitor for speaking events.</param>
    /// <param name="channelId">The optional channel ID to monitor for speaking events.</param>
    public Task SubscribeSpeakingStartAsync(string? lobbyId = null, string? channelId = null)
    {
        return SubscribeSpeakingStartAsync(new SpeakingStartPayload()
        {
            LobbyId = lobbyId,
            ChannelId = channelId
        });
    }

    /// <summary>
    /// Subscribes to the <c>SPEAKING_STOP</c> event using the provided payload.
    /// Fires <see cref="OnSpeakingStop"/> when a user stops speaking in the specified channel or lobby.
    /// Requires the <c>rpc.voice.read</c> scope.
    /// </summary>
    /// <param name="payload">The payload specifying the channel ID and/or lobby ID to subscribe to.</param>
    public async Task SubscribeSpeakingStopAsync(SpeakingStopPayload payload)
        => await SubscribeAsync(DiscordEventType.SpeakingStop, payload);

    /// <summary>
    /// Subscribes to the <c>SPEAKING_STOP</c> event for the specified channel or lobby.
    /// Fires <see cref="OnSpeakingStop"/> when a user stops speaking.
    /// Requires the <c>rpc.voice.read</c> scope.
    /// </summary>
    /// <param name="lobbyId">The optional lobby ID to monitor for speaking stop events.</param>
    /// <param name="channelId">The optional channel ID to monitor for speaking stop events.</param>
    public Task SubscribeSpeakingStopAsync(string? lobbyId = null, string? channelId = null)
    {
        return SubscribeSpeakingStopAsync(new SpeakingStopPayload()
        {
            LobbyId = lobbyId,
            ChannelId = channelId
        });
    }

    /// <summary>
    /// Subscribes to the <c>ACTIVITY_LAYOUT_MODE_UPDATE</c> event.
    /// Fires <see cref="OnActivityLayoutModeUpdate"/> when the user changes the layout mode in the Discord client.
    /// </summary>
    public async Task SubscribeActivityLayoutModeUpdateAsync()
        => await SubscribeAsync(DiscordEventType.ActivityLayoutModeUpdate);

    /// <summary>
    /// Subscribes to the <c>ORIENTATION_UPDATE</c> event.
    /// Fires <see cref="OnOrientationUpdate"/> when the screen orientation changes.
    /// </summary>
    public async Task SubscribeOrientationUpdateAsync()
        => await SubscribeAsync(DiscordEventType.OrientationUpdate);

    /// <summary>
    /// Subscribes to the <c>CURRENT_USER_UPDATE</c> event.
    /// Fires <see cref="OnCurrentUserUpdate"/> when the current user's object changes (e.g. username or avatar).
    /// Requires the <c>identify</c> scope.
    /// </summary>
    public async Task SubscribeCurrentUserUpdateAsync()
        => await SubscribeAsync(DiscordEventType.CurrentUserUpdate);

    /// <summary>
    /// Subscribes to the <c>CURRENT_GUILD_MEMBER_UPDATE</c> event for the specified guild.
    /// Fires <see cref="OnCurrentGuildMemberUpdate"/> when the current user's guild member object changes.
    /// Requires the <c>identify</c> and <c>guilds.members.read</c> scopes.
    /// </summary>
    /// <param name="guildId">The ID of the guild to monitor for guild member updates.</param>
    public Task SubscribeCurrentGuildMemberUpdateAsync(string guildId)
    {
        return SubscribeAsync(DiscordEventType.CurrentGuildMemberUpdate, new CurrentGuildMemberUpdatePayload()
        {
            GuildId = guildId
        });
    }

    /// <summary>
    /// Subscribes to the <c>CURRENT_GUILD_MEMBER_UPDATE</c> event using the provided payload.
    /// Fires <see cref="OnCurrentGuildMemberUpdate"/> when the current user's guild member object changes.
    /// Requires the <c>identify</c> and <c>guilds.members.read</c> scopes.
    /// </summary>
    /// <param name="payload">The payload specifying the guild ID to subscribe to.</param>
    public async Task SubscribeCurrentGuildMemberUpdateAsync(CurrentGuildMemberUpdatePayload payload)
        => await SubscribeAsync(DiscordEventType.CurrentGuildMemberUpdate, payload);

    /// <summary>
    /// Subscribes to the <c>THERMAL_STATE_UPDATE</c> event.
    /// Fires <see cref="OnThermalStateUpdate"/> when the Android or iOS thermal state changes in the Discord mobile app.
    /// </summary>
    public async Task SubscribeThermalStateUpdateAsync()
        => await SubscribeAsync(DiscordEventType.ThermalStateUpdate);

    /// <summary>
    /// Subscribes to the <c>ACTIVITY_INSTANCE_PARTICIPANTS_UPDATE</c> event.
    /// Fires <see cref="OnActivityInstanceParticipantsUpdate"/> when the number of participants in the Activity instance changes.
    /// </summary>
    public async Task SubscribeActivityInstanceParticipantsUpdateAsync()
        => await SubscribeAsync(DiscordEventType.ActivityInstanceParticipantsUpdate);

    /// <summary>
    /// Subscribes to the <c>RELATIONSHIP_UPDATE</c> event.
    /// Fires <see cref="OnRelationshipUpdate"/> when any of the current user's relationships change (e.g. friend requests, blocks).
    /// Requires the <c>relationships.read</c> scope.
    /// </summary>
    public async Task SubscribeRelationshipUpdateAsync()
        => await SubscribeAsync(DiscordEventType.RelationshipUpdate);

    /// <summary>
    /// Subscribes to the <c>ENTITLEMENT_CREATE</c> event.
    /// Fires <see cref="OnEntitlementCreate"/> when an entitlement is created for a SKU for the current user.
    /// </summary>
    public async Task SubscribeEntitlementCreateAsync()
        => await SubscribeAsync(DiscordEventType.EntitlementCreate);

    /// <summary>
    /// Subscribes to the <c>ACTIVITY_JOIN</c> event.
    /// Fires <see cref="OnActivityJoin"/> when the current user joins an Activity.
    /// </summary>
    public async Task SubscribeActivityJoinAsync()
        => await SubscribeAsync(DiscordEventType.ActivityJoin);

    /// <summary>
    /// Subscribes to the <c>QUEST_ENROLLMENT_STATUS_UPDATE</c> event.
    /// Fires <see cref="OnQuestEnrollmentStatusUpdate"/> when the quest enrollment status of the current user changes.
    /// </summary>
    public async Task SubscribeQuestEnrollmentStatusUpdateAsync()
        => await SubscribeAsync(DiscordEventType.QuestEnrollmentStatusUpdate);

    // Callback
    [JSInvokable]
    public async Task OnEventAsync(string key, string json)
    {
        var eventType = DiscordEventTypeExtensions.ToSdkEvent(key);

        switch (eventType)
        {
            case DiscordEventType.Ready:
                if (OnReady == null)
                    return;

                await OnReady.Invoke(
                    JsonSerializer.Deserialize<ReadyResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.Error:
                if (OnError == null)
                    return;

                await OnError.Invoke(
                    JsonSerializer.Deserialize<ErrorResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.VoiceStateUpdate:
                if (OnVoiceStateUpdate == null)
                    return;

                await OnVoiceStateUpdate.Invoke(
                    JsonSerializer.Deserialize<VoiceStateUpdateResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.SpeakingStart:
                if (OnSpeakingStart == null)
                    return;

                await OnSpeakingStart.Invoke(JsonSerializer.Deserialize<SpeakingStartResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.SpeakingStop:
                if (OnSpeakingStop == null)
                    return;

                await OnSpeakingStop.Invoke(JsonSerializer.Deserialize<SpeakingStopResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.ActivityLayoutModeUpdate:
                if (OnActivityLayoutModeUpdate == null)
                    return;

                await OnActivityLayoutModeUpdate.Invoke(
                    JsonSerializer.Deserialize<ActivityLayoutModeUpdateResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.OrientationUpdate:
                if (OnOrientationUpdate == null)
                    return;

                await OnOrientationUpdate.Invoke(
                    JsonSerializer.Deserialize<OrientationUpdateResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.CurrentUserUpdate:
                if (OnCurrentUserUpdate == null)
                    return;

                await OnCurrentUserUpdate.Invoke(
                    JsonSerializer.Deserialize<CurrentUserUpdateResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.CurrentGuildMemberUpdate:
                if (OnCurrentGuildMemberUpdate == null)
                    return;

                await OnCurrentGuildMemberUpdate.Invoke(
                    JsonSerializer.Deserialize<CurrentGuildMemberUpdateResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.ThermalStateUpdate:
                if (OnThermalStateUpdate == null)
                    return;

                await OnThermalStateUpdate.Invoke(
                    JsonSerializer.Deserialize<ThermalStateUpdateResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.ActivityInstanceParticipantsUpdate:
                if (OnActivityInstanceParticipantsUpdate == null)
                    return;

                await OnActivityInstanceParticipantsUpdate.Invoke(
                    JsonSerializer.Deserialize<ActivityInstanceParticipantsUpdateResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.RelationshipUpdate:
                if (OnRelationshipUpdate == null)
                    return;

                await OnRelationshipUpdate.Invoke(
                    JsonSerializer.Deserialize<RelationshipUpdateResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.EntitlementCreate:
                if (OnEntitlementCreate == null)
                    return;

                await OnEntitlementCreate.Invoke(
                    JsonSerializer.Deserialize<EntitlementCreateResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.ActivityJoin:
                if (OnActivityJoin == null)
                    return;

                await OnActivityJoin.Invoke(
                    JsonSerializer.Deserialize<ActivityJoinResult>(json, SerializationContext.Default.Options)!);
                return;

            case DiscordEventType.QuestEnrollmentStatusUpdate:
                if (OnQuestEnrollmentStatusUpdate == null)
                    return;

                await OnQuestEnrollmentStatusUpdate.Invoke(
                    JsonSerializer.Deserialize<QuestEnrollmentStatusUpdateResult>(json, SerializationContext.Default.Options)!);
                return;
        }
    }
}