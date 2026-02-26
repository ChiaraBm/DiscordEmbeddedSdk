using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Commands.Requests;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned after successfully authenticating a client
/// via <see cref="DiscordSdkService.AuthenticateAsync(AuthenticateRequest)"/>.
/// </summary>
public class AuthenticateResult
{
    /// <summary>
    /// The OAuth2 access token for the authenticated user.
    /// </summary>
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; }

    /// <summary>
    /// The authenticated Discord user.
    /// </summary>
    [JsonPropertyName("user")]
    public User User { get; set; }

    /// <summary>
    /// The array of OAuth2 scopes that were granted during authorization.
    /// </summary>
    [JsonPropertyName("scopes")]
    public string[] Scopes { get; set; }

    /// <summary>
    /// The ISO8601 timestamp at which the access token expires.
    /// </summary>
    [JsonPropertyName("expires")]
    public string Expires { get; set; }

    /// <summary>
    /// The Discord application associated with this authentication.
    /// </summary>
    [JsonPropertyName("application")]
    public Application Application { get; set; }
}