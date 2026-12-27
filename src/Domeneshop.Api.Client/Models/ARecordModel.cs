using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// An IPv4 DNS record.
/// </summary>
public sealed record class ARecordModel : DnsRecordModel
{
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.A;
}
