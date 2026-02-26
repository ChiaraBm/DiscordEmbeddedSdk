using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Requests;

/// <summary>
/// Represents the request payload for authorizing a new client with your app
/// via <see cref="DiscordSdkService.AuthorizeAsync(AuthorizeRequest)"/>.
/// </summary>
public class AuthorizeRequest
{
    /// <summary>
    /// Your Discord application's client ID.
    /// </summary>
    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    /// <summary>
    /// The OAuth2 response type. Should be <c>"code"</c> for the authorization code flow.
    /// </summary>
    [JsonPropertyName("response_type")]
    public string ResponseType { get; set; }

    /// <summary>
    /// An optional opaque value used to maintain state between the request and callback, or <c>null</c> if not needed.
    /// </summary>
    [JsonPropertyName("state")]
    public string? State { get; set; }

    /// <summary>
    /// Controls the authorization prompt behaviour. Use <c>"none"</c> to skip the prompt if the user has already authorized,
    /// or <c>null</c> to use the default behaviour.
    /// </summary>
    [JsonPropertyName("prompt")]
    public string? Prompt { get; set; }

    /// <summary>
    /// The array of OAuth2 scopes to request access to (e.g. <c>"identify"</c>, <c>"guilds"</c>).
    /// </summary>
    [JsonPropertyName("scope")]
    public string[] Scope { get; set; }

    /// <summary>
    /// The PKCE code challenge method. Use <c>"S256"</c> for SHA-256, or <c>null</c> if not using PKCE.
    /// </summary>
    [JsonPropertyName("code_challenge_method")]
    public string? CodeChallengeMethod { get; set; }

    /// <summary>
    /// The PKCE code challenge derived from the code verifier, or <c>null</c> if not using PKCE.
    /// </summary>
    [JsonPropertyName("code_challenge")]
    public string? CodeChallenge { get; set; }
}