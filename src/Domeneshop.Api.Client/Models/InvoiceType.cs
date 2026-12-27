using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Invoice types.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<InvoiceType>))]
public enum InvoiceType
{
    /// <summary>A standard invoice.</summary>
    [JsonStringEnumMemberName("invoice")]
    Invoice,

    /// <summary>A credit note.</summary>
    [JsonStringEnumMemberName("credit_note")]
    CreditNode
}
