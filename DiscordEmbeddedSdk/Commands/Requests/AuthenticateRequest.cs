using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Requests;

/// <summary>
/// Represents the request payload for authenticating an existing client with your app
/// via <see cref="DiscordSdkService.AuthenticateAsync(AuthenticateRequest)"/>.
/// </summary>
public class AuthenticateRequest
{
    /// <summary>
    /// A valid OAuth2 access token string obtained from the authorization flow.
    /// </summary>
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; }
}