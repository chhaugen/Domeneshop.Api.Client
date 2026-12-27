# Domeneshop.Api.Client

A .NET 11 client library for the [Domeneshop API](https://api.domeneshop.no/), built with [Refit](https://github.com/reactiveui/refit). It provides typed API models, source-generated JSON serialization, and a closed hierarchy for DNS record variants.

## Features

- Typed domains, DNS records, HTTP forwards, invoices, and Dynamic DNS endpoints.
- Basic authentication through `HttpClient`.
- Source-generated `System.Text.Json` serialization for Native AOT compatibility.
- A closed `DnsRecordModel` hierarchy with a dedicated record type for each DNS variant.
- Simulated TUnit tests that require no credentials or network access, plus opt-in live API tests.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- A Domeneshop API token and secret for live API use

The simulated tests do not require credentials or network access.

## Repository layout

| Path | Description |
| --- | --- |
| `src/Domeneshop.Api.Client` | Refit client library and API models |
| `src/Domeneshop.Api.Client.Playground` | Manual API smoke-test console application |
| `src/Domeneshop.Api.Client.Tests` | TUnit simulated and live API tests |
| `Domeneshop.Api.Client.slnx` | Solution file |
| `global.json` | Test runner configuration |

## Build

From the repository root:

```powershell
dotnet restore Domeneshop.Api.Client.slnx
dotnet build Domeneshop.Api.Client.slnx --no-restore
```

## Use the client

Create an `HttpClient` with the Domeneshop base address and Basic authentication, then create the Refit API interface:

```csharp
using System.Net.Http.Headers;
using System.Text;
using Chhaugen.Domeneshop.Api.Client;
using Chhaugen.Domeneshop.Api.Client.Models;
using Refit;

// Load credentials from a secret store in real applications.
var token = "your-token";
var secret = "your-secret";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri("https://api.domeneshop.no/v0/")
};

var credentials = Convert.ToBase64String(
    Encoding.UTF8.GetBytes($"{token}:{secret}"));
httpClient.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Basic", credentials);

var api = RestService.ForGenerated<IDomeneshopEndpoints>(
    httpClient,
    DomeneshopJsonSerializerContext.Default);

var domains = await api.ListDomainsAsync();
var domain = await api.FindDomainByIdAsync(domains[0].Id);
var records = await api.ListDnsRecordsAsync(domain.Id);
```

Passing `DomeneshopJsonSerializerContext.Default` configures Refit's source-generated JSON serialization, including web defaults and out-of-order metadata handling.

### Create and update a DNS record

Use the derived record type appropriate for the DNS variant:

```csharp
var newRecord = new ADnsRecordModel
{
    Host = "www",
    TimeToLiveSeconds = 60,
    Data = "192.0.2.1"
};

using var response = await api.AddDnsRecordAsync(domain.Id, newRecord);
await response.EnsureSuccessStatusCodeAsync();

var recordId = response.Content?.Id
    ?? throw new InvalidOperationException("The response did not contain a body.");

if (await api.FindDnsRecordByIdAsync(domain.Id, recordId) is ADnsRecordModel record)
{
    await api.UpdateDnsRecordByIdAsync(
        domain.Id,
        recordId,
        record with { Data = "192.0.2.2" });
}
```

`AddDnsRecordAsync` returns the full `ApiResponse<AddDnsRecordResponseModel>`, so the response body and `Location` header are both available.

### DNS record hierarchy

`DnsRecordModel` is a C# 15 closed base record. Its sealed variants are:

- `ADnsRecordModel`
- `AaaaDnsRecordModel`
- `AnameDnsRecordModel`
- `CaaDnsRecordModel`
- `CnameDnsRecordModel`
- `DsDnsRecordModel`
- `HttpsDnsRecordModel`
- `MxDnsRecordModel`
- `NsDnsRecordModel`
- `SrvDnsRecordModel`
- `SvcbDnsRecordModel`
- `TlsaDnsRecordModel`
- `TxtDnsRecordModel`

Use pattern matching when a record's variant-specific properties are needed. The JSON `type` field is handled by the serializer's polymorphic configuration.

## API surface

| Area | Methods |
| --- | --- |
| Domains | `ListDomainsAsync`, `FindDomainByIdAsync` |
| DNS | `ListDnsRecordsAsync`, `AddDnsRecordAsync`, `FindDnsRecordByIdAsync`, `UpdateDnsRecordByIdAsync`, `DeleteDnsRecordByIdAsync` |
| HTTP forwards | `ListForwardsAsync`, `AddForwardAsync`, `FindForwardByHostAsync`, `UpdateForwardByHostAsync`, `DeleteForwardByHostAsync` |
| Invoices | `ListInvoices`, `FindInvoiceByInvoiceNumberAsync` |
| Dynamic DNS | `DdnsUpdateAsync` |

All endpoints are exposed through `IDomeneshopEndpoints`.

## Playground

The Playground is a manual smoke test, not the automated test harness. It can create, update, and delete DNS records and HTTP forwards, and can issue Dynamic DNS updates. Use a dedicated test account and domain.

From the repository root, pass the token and secret as arguments:

```powershell
dotnet run --project src/Domeneshop.Api.Client.Playground/Domeneshop.Api.Client.Playground.csproj -- "your-token" "your-secret"
```

When no arguments are supplied, the Playground reads `Token` and `Secret` from its .NET user secrets.

## Tests

The test project uses TUnit with Microsoft.Testing.Platform. Use `dotnet run` rather than the older VSTest workflow.

### Simulated tests

The simulated suite covers all endpoint groups exposed by `IDomeneshopEndpoints`. It uses fake HTTP handlers and needs no Domeneshop credentials or network access:

```powershell
dotnet run --project src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj
```

### Live API tests

Live tests are opt-in and are excluded from normal runs. Configure a dedicated test domain and credentials using .NET user secrets or environment variables. From `src/Domeneshop.Api.Client.Tests`, the supported keys are:

- `Domeneshop:Token`
- `Domeneshop:Secret`
- `Domeneshop:DomainId`
- `Domeneshop:RunLiveTests`
- Optional: `Domeneshop:BaseAddress`

Environment variable names use `__`, for example `Domeneshop__RunLiveTests`. Environment values take precedence over user secrets.

Run only the live DNS test:

```powershell
dotnet run --project src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj -- --treenode-filter "/*/*/LiveDnsTests/*"
```

The live test creates a uniquely named DNS record and cleans it up in an `[After(Test)]` hook, including when the test fails. Do not use a production domain. See [the test README](src/Domeneshop.Api.Client.Tests/README.md) for the complete configuration and filtering commands.

### Native AOT

The test project has `PublishAot` enabled. For Windows x64:

```powershell
dotnet publish src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj -c Release -r win-x64
& "src/Domeneshop.Api.Client.Tests/bin/Release/net11.0/win-x64/publish/Chhaugen.Domeneshop.Api.Client.Tests.exe"
```

## Packaging

The GitHub Actions workflow publishes the `Chhaugen.Domeneshop.Api.Client` package to GitHub Packages when a version tag such as `v1.2.3` is pushed. Configure GitHub Packages credentials before consuming the package.

## Project notes

- The Playground and live tests can modify real Domeneshop resources; use dedicated test resources.

## License

MIT License. See [LICENSE.txt](LICENSE.txt).
