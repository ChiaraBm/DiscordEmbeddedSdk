using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Commands.Results;

/// <summary>
/// Represents the response returned when retrieving the current user's entitlements
/// via <see cref="DiscordSdkService.GetEntitlementsAsync"/>.
/// </summary>
public class GetEntitlementsResult
{
    /// <summary>
    /// The array of entitlements owned by the current user, representing their access to SKUs such as
    /// subscriptions, DLC, or consumables.
    /// </summary>
    [JsonPropertyName("entitlements")]
    public Entitlement[] Entitlements { get; set; }
}