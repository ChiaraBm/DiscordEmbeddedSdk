using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned when retrieving the current user's locale setting
/// via <see cref="DiscordSdkService.UserSettingsGetLocaleAsync"/>.
/// Requires the <c>identify</c> scope.
/// </summary>
public class UserSettingsGetLocaleResult
{
    /// <summary>
    /// The current user's locale string (e.g. <c>"en-US"</c>, <c>"fr"</c>, <c>"de"</c>).
    /// </summary>
    [JsonPropertyName("locale")]
    public string Locale { get; set; }
}