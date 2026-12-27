using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Invoice currencies.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<InvoiceCurrency>))]
public enum InvoiceCurrency
{
    /// <summary>Norwegian krone.</summary>
    [JsonStringEnumMemberName("NOK")]
    NOK,

    /// <summary>Swedish krona.</summary>
    [JsonStringEnumMemberName("SEK")]
    SEK,

    /// <summary>Danish krone.</summary>
    [JsonStringEnumMemberName("DKK")]
    DKK,

    /// <summary>British pound.</summary>
    [JsonStringEnumMemberName("GBP")]
    GBP,

    /// <summary>US dollar.</summary>
    [JsonStringEnumMemberName("USD")]
    USD,
}
