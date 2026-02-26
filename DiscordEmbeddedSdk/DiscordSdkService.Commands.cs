using DiscordEmbeddedSdk.Commands.Requests;
using DiscordEmbeddedSdk.Commands.Results;
using DiscordEmbeddedSdk.Data;
using Microsoft.JSInterop;

namespace DiscordEmbeddedSdk;

public partial class DiscordSdkService
{
    /// <summary>
    /// Authorizes a new client with your app using the specified client ID and scopes.
    /// </summary>
    /// <param name="clientId">Your Discord application's client ID.</param>
    /// <param name="scopes">An array of OAuth2 scopes to request (e.g. <c>"identify"</c>, <c>"guilds"</c>).</param>
    /// <param name="prompt">Optional prompt parameter. Use <c>"none"</c> to skip the authorization prompt if already authorized.</param>
    /// <returns>An <see cref="AuthorizeResult"/> containing the authorization code.</returns>
    public async Task<AuthorizeResult> AuthorizeAsync(string clientId, string[] scopes, string? prompt = null)
    {
        return await AuthorizeAsync(new AuthorizeRequest()
        {
            ClientId = clientId,
            Scope = scopes,
            ResponseType = "code",
            Prompt = prompt,
            State = ""
        });
    }

    /// <summary>
    /// Authorizes a new client with your app using the provided <see cref="AuthorizeRequest"/>.
    /// </summary>
    /// <param name="request">The authorization request parameters including client ID, scopes, and response type.</param>
    /// <returns>An <see cref="AuthorizeResult"/> containing the authorization code.</returns>
    public async Task<AuthorizeResult> AuthorizeAsync(AuthorizeRequest request)
        => await HandleAsync<AuthorizeResult>("authorize", request);

    /// <summary>
    /// Authenticates an existing client with your app using the provided access token.
    /// </summary>
    /// <param name="accessToken">A valid OAuth2 access token string.</param>
    /// <returns>An <see cref="AuthenticateResult"/> containing the access token, user info, scopes, expiry, and application details.</returns>
    public async Task<AuthenticateResult> AuthenticateAsync(string accessToken)
    {
        return await AuthenticateAsync(new AuthenticateRequest()
        {
            AccessToken = accessToken
        });
    }

    /// <summary>
    /// Authenticates an existing client with your app using the provided <see cref="AuthenticateRequest"/>.
    /// </summary>
    /// <param name="request">The authentication request containing the access token.</param>
    /// <returns>An <see cref="AuthenticateResult"/> containing the access token, user info, scopes, expiry, and application details.</returns>
    public async Task<AuthenticateResult> AuthenticateAsync(AuthenticateRequest request)
        => await HandleAsync<AuthenticateResult>("authenticate", request);

    /// <summary>
    /// Returns the channel ID of the currently connected channel.
    /// </summary>
    /// <exception cref="AggregateException">Thrown if <c>SetupAsync</c> has not been called before invoking this method.</exception>
    /// <returns>A string representing the current channel ID.</returns>
    public async Task<string> GetCurrentChannelAsync()
    {
        if (Module is null)
            throw new AggregateException($"You need to call {nameof(SetupAsync)} before calling any other api method");

        return await Module.InvokeAsync<string>("getProperty", "channelId");
    }

    /// <summary>
    /// Returns information about the channel for the specified channel ID.
    /// Requires the <c>guilds</c> scope for guild channels, or <c>guilds</c> and <c>dm_channels.read</c> for GDM channels.
    /// </summary>
    /// <param name="channelId">The ID of the channel to retrieve information for.</param>
    /// <returns>A <see cref="GetChannelResult"/> containing channel details including type, guild ID, voice states, and messages.</returns>
    public async Task<GetChannelResult> GetChannelAsync(string channelId)
    {
        return await GetChannelAsync(new GetChannelRequest()
        {
            ChannelId = channelId
        });
    }

    /// <summary>
    /// Returns information about the channel for the specified channel ID.
    /// Requires the <c>guilds</c> scope for guild channels, or <c>guilds</c> and <c>dm_channels.read</c> for GDM channels.
    /// </summary>
    /// <param name="request">The request containing the channel ID to retrieve information for.</param>
    /// <returns>A <see cref="GetChannelResult"/> containing channel details including type, guild ID, voice states, and messages.</returns>
    public async Task<GetChannelResult> GetChannelAsync(GetChannelRequest request)
        => await HandleAsync<GetChannelResult>("getChannel", request);

    /// <summary>
    /// Allows for opening an external link from within the Discord client.
    /// </summary>
    /// <param name="url">The external URL to open.</param>
    /// <returns>An <see cref="OpenExternalLinkResult"/> indicating whether the link was opened. Note: the <c>opened</c> field may be <c>null</c> on Discord clients prior to December 2024.</returns>
    public async Task<OpenExternalLinkResult> OpenExternalLinkAsync(string url)
    {
        return await OpenExternalLinkAsync(new OpenExternalLinkRequest()
        {
            Url = url
        });
    }

    /// <summary>
    /// Allows for opening an external link from within the Discord client.
    /// </summary>
    /// <param name="request">The request containing the URL to open.</param>
    /// <returns>An <see cref="OpenExternalLinkResult"/> indicating whether the link was opened. Note: the <c>opened</c> field may be <c>null</c> on Discord clients prior to December 2024.</returns>
    public async Task<OpenExternalLinkResult> OpenExternalLinkAsync(OpenExternalLinkRequest request)
        => await HandleAsync<OpenExternalLinkResult>("openExternalLink", request);

    /// <summary>
    /// Presents a modal dialog to share media to a channel or direct message.
    /// Only supported on Web; not available on iOS or Android.
    /// </summary>
    /// <param name="mediaUrl">The Discord CDN URL of the media to share.</param>
    public async Task OpenShareMomentDialogAsync(string mediaUrl)
    {
        await OpenShareMomentDialogAsync(new OpenShareMomentDialogRequest()
        {
            MediaUrl = mediaUrl
        });
    }

    /// <summary>
    /// Presents a modal dialog to share media to a channel or direct message.
    /// Only supported on Web; not available on iOS or Android.
    /// </summary>
    /// <param name="request">The request containing the Discord CDN media URL to share.</param>
    public async Task OpenShareMomentDialogAsync(OpenShareMomentDialogRequest request)
        => await HandleVoidAsync("openShareMomentDialog", request);

    /// <summary>
    /// Presents the file upload flow in the Discord client and returns the resulting image URL.
    /// </summary>
    /// <returns>An <see cref="InitiateImageUploadResult"/> containing the uploaded image URL.</returns>
    public async Task<InitiateImageUploadResult> InitiateImageUploadAsync()
        => await HandleAsync<InitiateImageUploadResult>("initiateImageUpload");

    /// <summary>
    /// Presents a modal dialog with the Channel Invite UI, allowing users to invite others without requiring additional OAuth scopes.
    /// </summary>
    public async Task OpenInviteDialogAsync()
        => await HandleVoidAsync("openInviteDialog");

    /// <summary>
    /// Modifies how your Activity's Rich Presence data is displayed in the Discord client.
    /// Requires the <c>rpc.activities.write</c> scope.
    /// </summary>
    /// <param name="activity">The <see cref="Activity"/> object describing the rich presence data to display.</param>
    public async Task SetActivityAsync(Activity activity)
    {
        await SetActivityAsync(new SetActivityRequest()
        {
            Activity = activity
        });
    }

    /// <summary>
    /// Modifies how your Activity's Rich Presence data is displayed in the Discord client.
    /// Requires the <c>rpc.activities.write</c> scope.
    /// </summary>
    /// <param name="request">The request containing the activity data to set.</param>
    public async Task SetActivityAsync(SetActivityRequest request)
        => await HandleVoidAsync("setActivity", request);

    /// <summary>
    /// Presents a modal for the user to share a link to your activity, optionally with a custom message and query parameters.
    /// </summary>
    /// <param name="message">The message to display alongside the shared link.</param>
    /// <param name="customId">An optional custom identifier to attach to the shared link.</param>
    /// <returns>A <see cref="ShareLinkResult"/> indicating whether the user successfully shared the link.</returns>
    public Task<ShareLinkResult> ShareLinkAsync(string message, string? customId = null)
    {
        return ShareLinkAsync(new ShareLinkRequest()
        {
            CustomId = customId,
            Message = message
        });
    }

    /// <summary>
    /// Presents a modal for the user to share a link to your activity, optionally with a custom message and query parameters.
    /// </summary>
    /// <param name="request">The request containing the message and optional custom ID for the shared link.</param>
    /// <returns>A <see cref="ShareLinkResult"/> indicating whether the user successfully shared the link.</returns>
    public async Task<ShareLinkResult> ShareLinkAsync(ShareLinkRequest request)
        => await HandleAsync<ShareLinkResult>("shareLink", request);

    /// <summary>
    /// Sets whether the Picture-in-Picture (PIP) window is interactive.
    /// Only supported on Web; not available on iOS or Android.
    /// </summary>
    /// <param name="request">The request specifying whether interactive PIP should be enabled.</param>
    /// <returns>A <see cref="SetConfigResult"/> confirming the updated PIP interactive state.</returns>
    public async Task<SetConfigResult> SetConfigAsync(SetConfigRequest request)
        => await HandleAsync<SetConfigResult>("setConfig", request);

    /// <summary>
    /// Locks the application to specific orientations in each of the supported layout modes (standard, PIP, and grid).
    /// Only supported on iOS and Android; not available on Web.
    /// </summary>
    /// <param name="request">
    /// The request specifying the orientation lock states for standard, PIP, and grid layout modes.
    /// Use values from <c>OrientationLockStateTypeObject</c> (e.g. <c>LANDSCAPE</c>, <c>PORTRAIT</c>, <c>UNLOCKED</c>).
    /// </param>
    public async Task SetOrientationLockStateAsync(SetOrientationLockStateRequest request)
        => await HandleVoidAsync("setOrientationLockState", request);

    /// <summary>
    /// Returns the current user's locale setting.
    /// Requires the <c>identify</c> scope.
    /// </summary>
    /// <returns>A <see cref="UserSettingsGetLocaleResult"/> containing the user's locale string (e.g. <c>"en-US"</c>).</returns>
    public async Task<UserSettingsGetLocaleResult> UserSettingsGetLocaleAsync()
        => await HandleAsync<UserSettingsGetLocaleResult>("userSettingsGetLocale");

    /// <summary>
    /// Presents a modal dialog prompting the user to enable hardware acceleration.
    /// Only supported on Web; not available on iOS or Android.
    /// </summary>
    /// <returns>An <see cref="EncourageHardwareAccelerationResult"/> indicating whether hardware acceleration is enabled.</returns>
    public async Task<EncourageHardwareAccelerationResult> EncourageHardwareAccelerationAsync()
        => await HandleAsync<EncourageHardwareAccelerationResult>("encourageHardwareAcceleration");

    /// <summary>
    /// Returns information about supported platform behaviors for the current Discord client.
    /// </summary>
    /// <returns>A <see cref="GetPlatformBehaviorsResult"/> describing platform-specific behavior flags, such as whether the iOS keyboard resizes the view.</returns>
    public async Task<GetPlatformBehaviorsResult> GetPlatformBehaviorsAsync()
        => await HandleAsync<GetPlatformBehaviorsResult>("getPlatformBehaviors");

    /// <summary>
    /// Returns all participants currently connected to the Activity instance.
    /// </summary>
    /// <returns>A <see cref="GetInstanceConnectedParticipantsResult"/> containing a list of connected <see cref="User"/> objects.</returns>
    public async Task<GetInstanceConnectedParticipantsResult> GetInstanceConnectedParticipantsAsync()
        => await HandleAsync<GetInstanceConnectedParticipantsResult>("getInstanceConnectedParticipants");

    /// <summary>
    /// Returns a list of entitlements for the current user, representing purchased SKUs or active subscriptions.
    /// </summary>
    /// <returns>A <see cref="GetEntitlementsResult"/> containing the list of <see cref="Entitlement"/> objects for the current user.</returns>
    public async Task<GetEntitlementsResult> GetEntitlementsAsync()
        => await HandleAsync<GetEntitlementsResult>("getEntitlements");

    /// <summary>
    /// Returns the permissions for the current user in the currently connected channel.
    /// Requires the <c>guilds.members.read</c> scope.
    /// </summary>
    /// <returns>A <see cref="GetChannelPermissionsResult"/> containing the user's permissions as a bitfield string.</returns>
    public async Task<GetChannelPermissionsResult> GetChannelPermissionsAsync()
        => await HandleAsync<GetChannelPermissionsResult>("getChannelPermissions");
}