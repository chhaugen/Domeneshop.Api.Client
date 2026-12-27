using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A Domeneshop domain.
/// </summary>
/// <param name="Id">The domain ID.</param>
/// <param name="Domain">The domain name.</param>
/// <param name="ExpiryDate">The domain expiration date.</param>
/// <param name="RegisteredDate">The domain registration date.</param>
/// <param name="Renew">Whether the domain is set to renew.</param>
/// <param name="Registrant">The domain registrant.</param>
/// <param name="Status">The domain status.</param>
/// <param name="Nameservers">The domain's name servers.</param>
/// <param name="Services">The enabled domain services.</param>
public record DomainModel(
    [property: JsonPropertyName("id")]
    int Id = 0,

    [property: JsonPropertyName("domain")]
    string? Domain = null,

    [property: JsonPropertyName("expiry_date")]
    DateOnly? ExpiryDate = null,

    [property: JsonPropertyName("registered_date")]
    DateOnly? RegisteredDate = null,

    [property: JsonPropertyName("renew")]
    bool? Renew = null,

    [property: JsonPropertyName("registrant")]
    string? Registrant = null,

    [property: JsonPropertyName("status")]
    StatusEnum? Status = null,

    [property: JsonPropertyName("nameservers")]
    IReadOnlyList<string>? Nameservers = null,

    [property: JsonPropertyName("services")]
    DomainServicesModel? Services = null
    );
