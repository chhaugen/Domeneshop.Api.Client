using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Services enabled for a domain.
/// </summary>
/// <param name="Registrar">Whether registrar services are enabled.</param>
/// <param name="Dns">Whether DNS service is enabled.</param>
/// <param name="Email">Whether email service is enabled.</param>
/// <param name="Webhotel">The web-hosting service tier.</param>
public record DomainServicesModel(
    [property: JsonPropertyName("registrar")]
    bool? Registrar = null,
    [property: JsonPropertyName("dns")]
    bool? Dns = null,
    [property: JsonPropertyName("email")]
    bool? Email = null,
    [property: JsonPropertyName("webhotel")]
    WebhotelEnum? Webhotel = null
    );
