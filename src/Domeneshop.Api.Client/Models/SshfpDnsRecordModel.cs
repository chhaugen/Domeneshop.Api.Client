using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// An SSH public key fingerprint DNS record.
/// </summary>
/// <remarks>
/// SSHFP is an additional record shape from the undocumented client surface and is
/// omitted from the supplied OpenAPI schema.
/// </remarks>
public sealed record class SshfpDnsRecordModel : DnsRecordModel
{
    /// <summary>
    /// The SSH public key algorithm: 1 for RSA, 2 for DSA, 3 for ECDSA, or 4 for Ed25519.
    /// </summary>
    [JsonPropertyName("algorithm")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public int? Algorithm { get; init; }

    /// <summary>
    /// The fingerprint hash type: 1 for SHA-1 or 2 for SHA-256.
    /// </summary>
    [JsonPropertyName("hash_type")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public int? HashType { get; init; }

    /// <summary>
    /// The SSH public key fingerprint in hexadecimal form.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordType Type => RecordType.SSHFP;
}
