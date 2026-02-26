using System.Text.Json.Serialization;
using DiscordEmbeddedSdk.Data;

namespace DiscordEmbeddedSdk.Events.Results;

/// <summary>
/// Represents the event payload received when the <c>ENTITLEMENT_CREATE</c> event fires,
/// containing the newly created entitlement for the current user.
/// </summary>
public class EntitlementCreateResult
{
    /// <summary>
    /// The entitlement that was created, representing the user's newly acquired access to a SKU.
    /// </summary>
    [JsonPropertyName("entitlement")]
    public Entitlement Entitlement { get; set; }
}