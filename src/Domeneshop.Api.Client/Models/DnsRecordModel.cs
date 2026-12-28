using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Base type for DNS records. The closed hierarchy contains one record type for each DNS record variant.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ADnsRecordModel), nameof(RecordType.A))]
[JsonDerivedType(typeof(AaaaDnsRecordModel), nameof(RecordType.AAAA))]
[JsonDerivedType(typeof(AnameDnsRecordModel), nameof(RecordType.ANAME))]
[JsonDerivedType(typeof(CaaDnsRecordModel), nameof(RecordType.CAA))]
[JsonDerivedType(typeof(CnameDnsRecordModel), nameof(RecordType.CNAME))]
[JsonDerivedType(typeof(DsDnsRecordModel), nameof(RecordType.DS))]
[JsonDerivedType(typeof(HttpsDnsRecordModel), nameof(RecordType.HTTPS))]
[JsonDerivedType(typeof(MxDnsRecordModel), nameof(RecordType.MX))]
[JsonDerivedType(typeof(NsDnsRecordModel), nameof(RecordType.NS))]
[JsonDerivedType(typeof(SrvDnsRecordModel), nameof(RecordType.SRV))]
[JsonDerivedType(typeof(SvcbDnsRecordModel), nameof(RecordType.SVCB))]
[JsonDerivedType(typeof(SshfpDnsRecordModel), nameof(RecordType.SSHFP))]
[JsonDerivedType(typeof(TlsaDnsRecordModel), nameof(RecordType.TLSA))]
[JsonDerivedType(typeof(TxtDnsRecordModel), nameof(RecordType.TXT))]
public closed record class DnsRecordModel
{
    /// <summary>
    /// ID of DNS record.
    /// </summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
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
    public abstract RecordType Type { get; }
}
