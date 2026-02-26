using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Commands.Results;

namespace DiscordEmbeddedSdk.Data;

/// <summary>
/// Represents a Discord application, returned as part of the <see cref="AuthenticateResult"/> response.
/// </summary>
public class Application
{
    /// <summary>
    /// The description of the application.
    /// </summary>
    [JsonPropertyName("description")]
    public string Description { get; set; }

    /// <summary>
    /// The icon hash of the application, or <c>null</c> if no icon is set.
    /// </summary>
    [JsonPropertyName("icon")]
    public string? Icon { get; set; }

    /// <summary>
    /// The unique ID of the application.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; }

    /// <summary>
    /// An optional array of RPC origin URLs authorized for this application, or <c>null</c> if none are configured.
    /// </summary>
    [JsonPropertyName("rpc_origins")]
    public string[]? RpcOrigins { get; set; }

    /// <summary>
    /// The name of the application.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; }
}