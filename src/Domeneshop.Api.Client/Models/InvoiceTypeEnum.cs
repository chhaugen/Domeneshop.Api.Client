using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Invoice types.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<InvoiceTypeEnum>))]
public enum InvoiceTypeEnum
{
    /// <summary>A standard invoice.</summary>
    [JsonStringEnumMemberName("invoice")]
    Invoice,

    /// <summary>A credit note.</summary>
    [JsonStringEnumMemberName("credit_node")]
    CreditNode
}
