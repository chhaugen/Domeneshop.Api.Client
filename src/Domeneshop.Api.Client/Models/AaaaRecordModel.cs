using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// An IPv6 DNS record.
/// </summary>
public sealed record class AaaaRecordModel : DnsRecordModel
{
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.AAAA;
}
