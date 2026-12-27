using Chhaugen.Domeneshop.Api.Client.Models;

namespace Chhaugen.Domeneshop.Api.Client.Tests;

public sealed class HttpForwardsEndpointsTests : FakeApiTestBase
{
    [Test]
    public async Task ForwardsCanBeManaged()
    {
        const string host = "api";
        var forward = new HttpForwardModel
        {
            Host = host,
            Url = "https://example.com",
            Frame = false
        };

        await Api.AddForwardAsync(1, forward);

        var found = await Api.FindForwardByHostAsync(1, host);
        await Assert.That(found.Url).IsEqualTo("https://example.com");

        await Api.UpdateForwardByHostAsync(
            1,
            host,
            found with { Url = "https://example.org" });
        var updated = await Api.FindForwardByHostAsync(1, host);
        await Assert.That(updated.Url).IsEqualTo("https://example.org");

        var forwards = await Api.ListForwardsAsync(1);
        await Assert.That(forwards.Count).IsEqualTo(2);

        await Api.DeleteForwardByHostAsync(1, host);

        var remaining = await Api.ListForwardsAsync(1);
        await Assert.That(remaining.Count).IsEqualTo(1);
    }
}