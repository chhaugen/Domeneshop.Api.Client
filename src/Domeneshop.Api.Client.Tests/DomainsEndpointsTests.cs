using Chhaugen.Domeneshop.Api.Client.Models;

namespace Chhaugen.Domeneshop.Api.Client.Tests;

public sealed class DomainsEndpointsTests : FakeApiTestBase
{
    [Test]
    public async Task DomainsCanBeListedAndFound()
    {
        var domains = await Api.ListDomainsAsync();
        await Assert.That(domains.Count).IsEqualTo(2);

        var filtered = await Api.ListDomainsAsync(domain: "example.no");
        await Assert.That(filtered.Count).IsEqualTo(1);
        await Assert.That(filtered[0].Domain).IsEqualTo("example.no");

        var domain = await Api.FindDomainByIdAsync(1);
        await Assert.That(domain.Domain).IsEqualTo("example.com");
        await Assert.That(domain.Status == StatusEnum.Active).IsTrue();
    }
}