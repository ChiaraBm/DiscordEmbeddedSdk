using System.Text.Json.Serialization;

namespace DiscordEmbeddedSdk.Data;

/// <summary>
/// Represents a Discord entitlement, indicating that a user has access to a premium offering such as
/// a subscription, DLC, or consumable SKU. Returned by <see cref="DiscordSdkService.GetEntitlementsAsync"/>.
/// </summary>
public class Entitlement
{
    /// <summary>
    /// The unique ID of the entitlement.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>
    /// The ID of the SKU this entitlement is for.
    /// </summary>
    [JsonPropertyName("sku_id")]
    public string SkuId { get; set; } = null!;

    /// <summary>
    /// The ID of the application this entitlement belongs to.
    /// </summary>
    [JsonPropertyName("application_id")]
    public string ApplicationId { get; set; } = null!;

    /// <summary>
    /// The ID of the user that owns this entitlement.
    /// </summary>
    [JsonPropertyName("user_id")]
    public string UserId { get; set; } = null!;

    /// <summary>
    /// Flags related to the gift code associated with this entitlement, if applicable.
    /// </summary>
    [JsonPropertyName("gift_code_flags")]
    public int GiftCodeFlags { get; set; }

    /// <summary>
    /// The type of entitlement (e.g. purchase, subscription, free, or developer gift).
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; }

    /// <summary>
    /// The ID of the user who gifted this entitlement, or <c>null</c> if it was not gifted.
    /// </summary>
    [JsonPropertyName("gifter_user_id")]
    public string? GifterUserId { get; set; }

    /// <summary>
    /// The application branches this entitlement grants access to, or <c>null</c> if not applicable.
    /// </summary>
    [JsonPropertyName("branches")]
    public string[]? Branches { get; set; }

    /// <summary>
    /// The ISO8601 timestamp at which this entitlement becomes valid, or <c>null</c> for non-subscription entitlements.
    /// </summary>
    [JsonPropertyName("starts_at")]
    public string? StartsAt { get; set; }

    /// <summary>
    /// The ISO8601 timestamp at which this entitlement expires, or <c>null</c> for non-subscription entitlements.
    /// </summary>
    [JsonPropertyName("ends_at")]
    public string? EndsAt { get; set; }

    /// <summary>
    /// The ID of the parent entitlement, or <c>null</c> if this entitlement has no parent.
    /// </summary>
    [JsonPropertyName("parent_id")]
    public string? ParentId { get; set; }

    /// <summary>
    /// Whether this entitlement has been consumed, or <c>null</c> if not applicable (e.g. for non-consumable SKUs).
    /// </summary>
    [JsonPropertyName("consumed")]
    public bool? Consumed { get; set; }

    /// <summary>
    /// Whether this entitlement has been deleted, or <c>null</c> if not applicable.
    /// </summary>
    [JsonPropertyName("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>
    /// The ID of the gift code batch this entitlement belongs to, or <c>null</c> if it was not created via a batch.
    /// </summary>
    [JsonPropertyName("gift_code_batch_id")]
    public string? GiftCodeBatchId { get; set; }
}