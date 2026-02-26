using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>READY</c> event fires,
/// indicating the SDK has successfully connected to the Discord client.
/// </summary>
public class ReadyResult
{
    /// <summary>
    /// The version of the RPC protocol being used.
    /// </summary>
    [JsonPropertyName("v")]
    public int V { get; set; }

    /// <summary>
    /// Server configuration details provided by the Discord client upon connection.
    /// </summary>
    [JsonPropertyName("config")]
    public ReadyEventConfig Config { get; set; }

    /// <summary>
    /// The current user that is logged into the Discord client.
    /// </summary>
    [JsonPropertyName("user")]
    public User User { get; set; }
}

/// <summary>
/// Represents the server configuration details provided as part of the <c>READY</c> event payload.
/// </summary>
public class ReadyEventConfig
{
    /// <summary>
    /// The hostname of the Discord CDN (e.g. <c>cdn.discordapp.com</c>).
    /// </summary>
    [JsonPropertyName("cdn_host")]
    public string CdnHost { get; set; }

    /// <summary>
    /// The base URL of the Discord API (e.g. <c>//discord.com/api</c>).
    /// </summary>
    [JsonPropertyName("api_endpoint")]
    public string ApiEndpoint { get; set; }

    /// <summary>
    /// The environment the Discord client is running in (e.g. <c>"production"</c>).
    /// </summary>
    [JsonPropertyName("environment")]
    public string Environment { get; set; }
}