using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Base type for DNS records. The closed hierarchy contains one record type for each DNS record variant.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ARecordModel), nameof(RecordTypeEnum.A))]
[JsonDerivedType(typeof(AaaaRecordModel), nameof(RecordTypeEnum.AAAA))]
[JsonDerivedType(typeof(CnameRecordModel), nameof(RecordTypeEnum.CNAME))]
[JsonDerivedType(typeof(MxRecordModel), nameof(RecordTypeEnum.MX))]
[JsonDerivedType(typeof(SrvRecordModel), nameof(RecordTypeEnum.SRV))]
[JsonDerivedType(typeof(TlsaRecordModel), nameof(RecordTypeEnum.TLSA))]
[JsonDerivedType(typeof(TxtRecordModel), nameof(RecordTypeEnum.TXT))]
public closed record class DnsRecordModel
{
    /// <summary>
    /// ID of DNS record.
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; init; }

    /// <summary>
    /// The host/subdomain the DNS record applies to.
    /// </summary>
    [JsonPropertyName("host")]
    public string? Host { get; init; }

    /// <summary>
    /// TTL of DNS record in seconds. Must be a multiple of 60.
    /// </summary>
    [JsonPropertyName("ttl")]
    public int TimeToLiveSeconds { get; init; } = 3600;

    /// <summary>
    /// The DNS record type.
    /// </summary>
    [JsonIgnore]
    public abstract RecordTypeEnum Type { get; }
}
