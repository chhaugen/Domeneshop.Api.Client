using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A TLSA certificate association DNS record.
/// </summary>
public sealed record class TlsaRecordModel : DnsRecordModel
{
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    [JsonPropertyName("usage")]
    public short? Usage { get; init; }

    [JsonPropertyName("selector")]
    public short? Selector { get; init; }

    [JsonPropertyName("dtype")]
    public short? Dtype { get; init; }

    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.TLSA;
}
