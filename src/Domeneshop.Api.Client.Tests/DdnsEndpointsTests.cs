namespace Chhaugen.Domeneshop.Api.Client.Tests;

public sealed class DdnsEndpointsTests : FakeApiTestBase
{
    [Test]
    public async Task DdnsUpdateSendsHostnameAndIp()
    {
        await Api.DdnsUpdateAsync("www.example.com", "192.0.2.1");

        await Assert.That(Handler.DdnsRequestCount).IsEqualTo(1);
        await Assert.That(Handler.LastHostname).IsEqualTo("www.example.com");
        await Assert.That(Handler.LastMyIp).IsEqualTo("192.0.2.1");
    }
}