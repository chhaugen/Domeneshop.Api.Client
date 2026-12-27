using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// An IPv6 DNS record.
/// </summary>
public sealed record class AaaaRecordModel : DnsRecordModel
{
    /// <summary>
    /// The IPv6 address.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.AAAA;
}
