using Chhaugen.Domeneshop.Api.Client.Tests.Fakes;
using Refit;

namespace Chhaugen.Domeneshop.Api.Client.Tests;

public abstract class FakeApiTestBase : IDisposable
{
    private readonly HttpClient _httpClient;

    protected FakeApiTestBase()
    {
        Handler = new FakeApiHttpMessageHandler();
        _httpClient = new HttpClient(Handler)
        {
            BaseAddress = new Uri("https://api.domeneshop.no/v0/")
        };

        Api = RestService.ForGenerated<IDomeneshopEndpoints>(
            _httpClient,
            DomeneshopJsonSerializerContext.Default);
    }

    protected IDomeneshopEndpoints Api { get; }

    protected FakeApiHttpMessageHandler Handler { get; }

    public void Dispose()
    {
        _httpClient.Dispose();
        Handler.Dispose();
        GC.SuppressFinalize(this);
    }
}