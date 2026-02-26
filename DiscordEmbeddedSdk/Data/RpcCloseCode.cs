namespace DiscordEmbeddedSdk.Data;

/// <summary>
/// Represents the RPC close codes used when closing a Discord embedded application
/// via <see cref="DiscordSdkService.CloseAsync"/>.
/// </summary>
public enum RpcCloseCode
{
    /// <summary>The connection was closed normally.</summary>
    CloseNormal = 1000,

    /// <summary>The connection was closed because an unsupported data type was received.</summary>
    CloseUnsupported = 1003,

    /// <summary>The connection was closed abnormally (e.g. without sending a close frame).</summary>
    CloseAbnormal = 1006,

    /// <summary>The provided client ID is invalid.</summary>
    InvalidClientId = 4000,

    /// <summary>The provided origin is not authorized for this application.</summary>
    InvalidOrigin = 4001,

    /// <summary>The connection is being rate limited.</summary>
    RateLimited = 4002,

    /// <summary>The OAuth2 token has been revoked and is no longer valid.</summary>
    TokenRevoked = 4003,

    /// <summary>The RPC version specified is invalid or unsupported.</summary>
    InvalidVersion = 4004,

    /// <summary>The encoding specified in the connection is invalid or unsupported.</summary>
    InvalidEncoding = 4005
}