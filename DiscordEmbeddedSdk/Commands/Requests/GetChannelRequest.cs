using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Commands.Requests;

/// <summary>
/// Represents the request payload for retrieving information about a specific channel
/// via <see cref="DiscordSdkService.GetChannelAsync(GetChannelRequest)"/>.
/// </summary>
public class GetChannelRequest
{
    /// <summary>
    /// The ID of the channel to retrieve information for.
    /// </summary>
    [JsonPropertyName("channel_id")]
    public string ChannelId { get; set; }
}