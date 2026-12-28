# Domeneshop.Api.Client

A .NET 11 client library for the [Domeneshop API](https://api.domeneshop.no/), built with [Refit](https://github.com/reactiveui/refit). It provides typed API models, source-generated JSON serialization, and a closed hierarchy for DNS record variants.

## Features

- Typed domains, DNS records, HTTP forwards, invoices, and Dynamic DNS endpoints.
- Basic authentication through `HttpClient`.
- Source-generated `System.Text.Json` serialization for Native AOT compatibility.
- A closed `DnsRecordModel` hierarchy with a dedicated record type for each DNS variant.
- Simulated TUnit tests that require no credentials or network access, plus a manual Playground smoke test.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- A Domeneshop API token and secret for live API use

The simulated tests do not require credentials or network access.

## Repository layout

| Path | Description |
| --- | --- |
| `src/Domeneshop.Api.Client` | Refit client library and API models |
| `src/Domeneshop.Api.Client.Playground` | Manual API CRUD smoke-test console application with cleanup |
| `src/Domeneshop.Api.Client.Tests` | TUnit simulated tests |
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
- `SshfpDnsRecordModel`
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
| Invoices | `ListInvoicesAsync`, `FindInvoiceByInvoiceNumberAsync` |
| Dynamic DNS | `DdnsUpdateAsync` |

All endpoints are exposed through `IDomeneshopEndpoints`.

## Playground

The Playground is a manual smoke test, not the automated test harness. It exercises all endpoint groups:

- Domain list, filter, and lookup operations.
- DNS list and response deserialization for all 14 record types. CRUD operations for writable types use unique hosts (ANAME uses the root host when safe and ID-based list verification); HTTPS and SVCB are read-only and are only inspected. Record types rejected by the API are reported and skipped, and cleanup still removes any partially created records.
- HTTP forward list, create, lookup, update, and delete operations.
- Dynamic DNS create/update operations, with the resulting DNS record cleaned up.
- Invoice list, status filters, and lookup operations when invoices are available.

Each run uses unique DNS and forward host names. Forward test hosts are generated without hyphens to work around an observed Domeneshop forward-item route issue; the client does not reject hyphenated hosts. The Playground does not modify pre-existing records, and cleanup runs after both successful and failed runs. A successful run verifies that no test resources remain. Use a dedicated test account and domain.

HTTPS and SVCB records are read-only through the public API. The Playground never attempts to create, update, or delete them; it only includes any returned HTTPS or SVCB records in its read output.

SSHFP support was added from the undocumented surface used by [trygvelo/DomeneshopClient](https://github.com/trygvelo/DomeneshopClient). SSHFP is omitted from the supplied OpenAPI schema, so its live write behavior should be verified on a dedicated test domain.

ANAME is only supported at the root level by the live API. The Playground attempts an ANAME CRUD test at `@` only when no conflicting root DNS records or forwards exist; otherwise it skips ANAME without modifying existing resources. Its list verification uses the unfiltered DNS list and selects the test record by ID because the API does not support ANAME's root host/type filters.

**Note on hyphenated forward hosts:** The official [python-domeneshop](https://github.com/domeneshop/python-domeneshop) and [domeneshop.js](https://github.com/domeneshop/domeneshop.js) clients pass the host directly in `/domains/{domainId}/forwards/{host}`; they do not specially filter, encode, or work around hyphens. If the API returns `404` for a hyphenated forward-item route, those clients surface the error too. The Playground's hyphen-free hosts are only a workaround, not a client-side restriction. Removing the hyphen only for lookup was also observed to return `404`, so it does not resolve the issue.

From the repository root, pass the token, secret, and optionally the domain ID:

```powershell
dotnet run --project src/Domeneshop.Api.Client.Playground/Domeneshop.Api.Client.Playground.csproj -- "your-token" "your-secret" "your-domain-id"
```

The domain ID is optional; without it, the Playground selects the first DNS-enabled domain. When no arguments are supplied, configuration is read from user secrets first and environment variables take precedence. Supported keys are `Domeneshop:Token`, `Domeneshop:Secret`, and `Domeneshop:DomainId` (environment variables use `__`, such as `Domeneshop__Token`). Explicit command-line arguments take precedence over configuration.

## Tests

The test project uses TUnit with Microsoft.Testing.Platform. Use `dotnet run` rather than the older VSTest workflow.

### Simulated tests

The simulated suite covers all endpoint groups exposed by `IDomeneshopEndpoints`. It uses fake HTTP handlers and needs no Domeneshop credentials or network access:

```powershell
dotnet run --project src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj
```

### Native AOT

The test project has `PublishAot` enabled. For Windows x64:

```powershell
dotnet publish src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj -c Release -r win-x64
& "src/Domeneshop.Api.Client.Tests/bin/Release/net11.0/win-x64/publish/Chhaugen.Domeneshop.Api.Client.Tests.exe"
```

## Packaging

The GitHub Actions workflow publishes the `Chhaugen.Domeneshop.Api.Client` package to GitHub Packages when a version tag such as `v1.2.3` is pushed. Configure GitHub Packages credentials before consuming the package.

## Project notes

- The Playground can modify real Domeneshop resources; use a dedicated test domain. Its unique test resources are removed during cleanup.

## License

MIT License. See [LICENSE.txt](LICENSE.txt).
