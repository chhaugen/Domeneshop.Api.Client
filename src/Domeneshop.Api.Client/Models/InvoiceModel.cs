using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// An invoice or credit note.
/// </summary>
/// <param name="Id">The invoice ID or number.</param>
/// <param name="Type">The invoice type.</param>
/// <param name="Amount">The invoice amount.</param>
/// <param name="Currency">The invoice currency.</param>
/// <param name="DueDate">The invoice due date, if applicable.</param>
/// <param name="IssuedDate">The invoice issue date.</param>
/// <param name="PaidDate">The payment date, if applicable.</param>
/// <param name="Status">The invoice status.</param>
/// <param name="Url">The invoice URL.</param>
public record InvoiceModel(
    [property: JsonPropertyName("id")]
    int Id = default,

    [property: JsonPropertyName("type")]
    InvoiceTypeEnum Type = default,

    [property: JsonPropertyName("amount")]
    int Amount = default,

    [property: JsonPropertyName("currency")]
    InvoiceCurrencyEnum Currency = default,

    [property: JsonPropertyName("due_date")]
    DateOnly? DueDate = null,

    [property: JsonPropertyName("issued_date")]
    DateOnly? IssuedDate = null,

    [property: JsonPropertyName("paid_date")]
    DateOnly? PaidDate = null,

    [property: JsonPropertyName("status")]
    InvoiceStatusEnum Status = default,

    [property: JsonPropertyName("url")]
    [StringSyntax(StringSyntaxAttribute.Uri)]
    string? Url = null
    );
