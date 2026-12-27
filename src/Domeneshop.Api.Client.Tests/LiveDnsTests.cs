using Chhaugen.Domeneshop.Api.Client.Models;
using Microsoft.Extensions.Configuration;
using Refit;
using System.Net.Http.Headers;
using System.Text;

namespace Chhaugen.Domeneshop.Api.Client.Tests;

[Explicit]
public sealed class LiveDnsTests : IDisposable
{
    private readonly IConfiguration _configuration;
    private IDomeneshopEndpoints? _api;
    private HttpClient? _httpClient;
    private int _domainId;
    private string? _host;

    public LiveDnsTests()
    {
        _configuration = DomeneshopTestConfiguration.Build();
    }

    [Before(Test)]
    public void Setup()
    {
        if (!bool.TryParse(_configuration["Domeneshop:RunLiveTests"], out var enabled) || !enabled)
        {
            Skip.Test("Set Domeneshop:RunLiveTests=true to run live Domeneshop tests.");
            return;
        }

        var token = _configuration["Domeneshop:Token"];
        var secret = _configuration["Domeneshop:Secret"];
        var domainId = _configuration["Domeneshop:DomainId"];

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(secret) ||
            !int.TryParse(domainId, out var parsedDomainId))
        {
            Skip.Test(
                "Live tests require Domeneshop:Token, Domeneshop:Secret, and a valid Domeneshop:DomainId.");
            return;
        }

        _domainId = parsedDomainId;
        _host = $"tunit-{Guid.NewGuid():N}";

        var baseAddress = _configuration["Domeneshop:BaseAddress"];
        if (string.IsNullOrWhiteSpace(baseAddress))
            baseAddress = "https://api.domeneshop.no/v0/";
        if (!baseAddress.EndsWith('/'))
            baseAddress += "/";

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseAddress)
        };

        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{token}:{secret}"));
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);

        _api = RestService.ForGenerated<IDomeneshopEndpoints>(
            _httpClient,
            DomeneshopRefitSettings.Default);
    }

    [Test]
    [Category("LiveApi")]
    public async Task DnsRecordCanBeCreatedAndFound()
    {
        var record = new RecordModel
        {
            Host = _host!,
            TimeToLiveSeconds = 60,
            Type = RecordTypeEnum.A,
            Data = "192.0.2.1"
        };

        int recordId;
        using (var response = await _api!.AddDnsRecordAsync(_domainId, record))
        {
            await response.EnsureSuccessStatusCodeAsync();
            recordId = response.Content?.Id
                ?? throw new InvalidOperationException("The response did not contain a body.");
        }

        var found = await _api.FindDnsRecordByIdAsync(_domainId, recordId);
        await Assert.That(found.Host).IsEqualTo(_host);
    }

    [After(Test)]
    public async Task Cleanup()
    {
        if (_api is null || _host is null)
            return;

        var records = await _api.ListDnsRecordsAsync(
            _domainId,
            host: _host,
            cancellationToken: CancellationToken.None);

        foreach (var record in records.Where(record => record.Host == _host))
        {
            await _api.DeleteDnsRecordByIdAsync(
                _domainId,
                record.Id,
                CancellationToken.None);
        }
    }

    public void Dispose() => _httpClient?.Dispose();
}