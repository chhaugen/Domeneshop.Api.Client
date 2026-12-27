using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Domain statuses.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<StatusEnum>))]
public enum StatusEnum
{
    /// <summary>The domain is active.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>The domain has expired.</summary>
    [JsonStringEnumMemberName("expired")]
    Expired,

    /// <summary>The domain is deactivated.</summary>
    [JsonStringEnumMemberName("deactivated")]
    Deactivated,

    /// <summary>The domain is pending deletion and can be restored.</summary>
    [JsonStringEnumMemberName("pendingDeleteRestorable")]
    PendingDeleteRestorable,
}
