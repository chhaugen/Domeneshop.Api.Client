using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A TLSA certificate association DNS record.
/// </summary>
public sealed record class TlsaRecordModel : DnsRecordModel
{
    /// <summary>
    /// The certificate association data.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// The certificate usage.
    /// </summary>
    [JsonPropertyName("usage")]
    public short? Usage { get; init; }

    /// <summary>
    /// The certificate selector.
    /// </summary>
    [JsonPropertyName("selector")]
    public short? Selector { get; init; }

    /// <summary>
    /// The certificate matching type.
    /// </summary>
    [JsonPropertyName("dtype")]
    public short? Dtype { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.TLSA;
}
