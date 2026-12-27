using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Invoice statuses.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<InvoiceStatus>))]
public enum InvoiceStatus
{
    /// <summary>The invoice is unpaid.</summary>
    [JsonStringEnumMemberName("unpaid")]
    [EnumMember(Value = "unpaid")]
    Unpaid,

    /// <summary>The invoice is paid.</summary>
    [JsonStringEnumMemberName("paid")]
    [EnumMember(Value = "paid")]
    Paid,

    /// <summary>The invoice or credit note is settled.</summary>
    [JsonStringEnumMemberName("settled")]
    [EnumMember(Value = "settled")]
    Settled
}
