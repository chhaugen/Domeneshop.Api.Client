using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// DNS record types.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<RecordType>))]
public enum RecordType
{
    /// <summary>An IPv4 address record.</summary>
    [JsonStringEnumMemberName("A")]
    A,

    /// <summary>An IPv6 address record.</summary>
    [JsonStringEnumMemberName("AAAA")]
    AAAA,

    /// <summary>A canonical name record.</summary>
    [JsonStringEnumMemberName("CNAME")]
    CNAME,

    /// <summary>A mail exchange record.</summary>
    [JsonStringEnumMemberName("MX")]
    MX,

    /// <summary>A service locator record.</summary>
    [JsonStringEnumMemberName("SRV")]
    SRV,

    /// <summary>A certificate association record.</summary>
    [JsonStringEnumMemberName("TLSA")]
    TLSA,

    /// <summary>A text record.</summary>
    [JsonStringEnumMemberName("TXT")]
    TXT,

    /// <summary>An alias record.</summary>
    [JsonStringEnumMemberName("ANAME")]
    ANAME,

    /// <summary>A certification authority authorization record.</summary>
    [JsonStringEnumMemberName("CAA")]
    CAA,

    /// <summary>A DNS Security Algorithm record.</summary>
    [JsonStringEnumMemberName("DS")]
    DS,

    /// <summary>An HTTPS service binding record returned by the API (read-only).</summary>
    [JsonStringEnumMemberName("HTTPS")]
    HTTPS,

    /// <summary>A name server record.</summary>
    [JsonStringEnumMemberName("NS")]
    NS,

    /// <summary>A service binding record returned by the API (read-only).</summary>
    [JsonStringEnumMemberName("SVCB")]
    SVCB,

    /// <summary>An SSH public key fingerprint record.</summary>
    [JsonStringEnumMemberName("SSHFP")]
    SSHFP,

}
