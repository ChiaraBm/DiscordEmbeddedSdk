using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>ERROR</c> event fires,
/// containing the error code and message returned by the Discord client.
/// </summary>
public class ErrorResult
{
    /// <summary>
    /// The Discord RPC error code (e.g. <c>4006</c> for not authenticated or invalid scope).
    /// </summary>
    [JsonPropertyName("code")]
    public int Code { get; set; }

    /// <summary>
    /// A human-readable description of the error.
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; }
}