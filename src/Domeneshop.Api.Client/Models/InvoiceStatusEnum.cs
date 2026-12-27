using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Invoice statuses.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<InvoiceStatusEnum>))]
public enum InvoiceStatusEnum
{
    /// <summary>The invoice is unpaid.</summary>
    [JsonStringEnumMemberName("unpaid")]
    Unpaid,

    /// <summary>The invoice is paid.</summary>
    [JsonStringEnumMemberName("paid")]
    Paid,

    /// <summary>The invoice or credit note is settled.</summary>
    [JsonStringEnumMemberName("settled")]
    Settled
}
