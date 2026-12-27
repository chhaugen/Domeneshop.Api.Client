namespace Chhaugen.Domeneshop.Api.Client;

/// <summary>
/// Combines all Domeneshop API endpoint groups.
/// </summary>
public interface IDomeneshopEndpoints :
    IDomainsEndpoints,
    IDnsEndpoints,
    IDdnsEndpoints,
    IHttpForwardsEndpoints,
    IInvoicesEndpoints
{
}
