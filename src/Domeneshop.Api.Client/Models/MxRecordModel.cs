using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A mail exchange DNS record.
/// </summary>
public sealed record class MxRecordModel : DnsRecordModel
{
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    [JsonPropertyName("priority")]
    public short? Priority { get; init; }

    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.MX;
}
