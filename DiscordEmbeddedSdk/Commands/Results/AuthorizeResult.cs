using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Commands.Requests;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned after successfully authorizing a client
/// via <see cref="DiscordSdkService.AuthorizeAsync(AuthorizeRequest)"/>.
/// </summary>
public class AuthorizeResult
{
    /// <summary>
    /// The OAuth2 authorization code to be exchanged for an access token via the Discord token endpoint.
    /// </summary>
    [JsonPropertyName("code")]
    public string Code { get; set; }
}