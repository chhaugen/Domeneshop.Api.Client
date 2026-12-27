# Domeneshop.Api.Client.Tests

TUnit tests for the Domeneshop client. TUnit uses Microsoft.Testing.Platform; use the `dotnet run` commands below rather than the old VSTest path.

## Simulated tests

The simulated tests use `FakeDnsHttpMessageHandler` and `FakeApiHttpMessageHandler`; no Domeneshop credentials or network access are required. They cover the DNS, domains, HTTP forwards, invoices, and Dynamic DNS endpoints exposed by `IDomeneshopEndpoints`.

From the repository root:

```powershell
dotnet run --project src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj
```

## Native AOT

The test project has `PublishAot` enabled. For Windows x64, publish and run the native executable from the repository root:

```powershell
dotnet publish src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj -c Release -r win-x64
& "src/Domeneshop.Api.Client.Tests/bin/Release/net11.0/win-x64/publish/Chhaugen.Domeneshop.Api.Client.Tests.exe"
```

The fake handler uses the library's source-generated JSON serializer context, so the Native AOT publish does not require reflection-based JSON serialization.

## Live API tests

Live tests are marked `[Explicit]` and are excluded from normal test runs. Configure a dedicated test domain and credentials using either .NET user secrets or environment variables.

The project already has a `UserSecretsId`. From this project directory, set the local values:

```powershell
dotnet user-secrets set "Domeneshop:Token" "your-token"
dotnet user-secrets set "Domeneshop:Secret" "your-secret"
dotnet user-secrets set "Domeneshop:DomainId" "123456"
dotnet user-secrets set "Domeneshop:RunLiveTests" "true"
```

The equivalent environment variables are `Domeneshop__Token`, `Domeneshop__Secret`, `Domeneshop__DomainId`, and `Domeneshop__RunLiveTests`. `Domeneshop__BaseAddress` can optionally override `https://api.domeneshop.no/v0/`.

Run only the live tests:

From the repository root:

```powershell
dotnet run --project src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj -- --treenode-filter "/*/*/LiveDnsTests/*"
```

Or run all tests tagged `LiveApi`:

```powershell
dotnet run --project src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj -- --treenode-filter "/*/*/*/*[Category=LiveApi]"
```

The live test creates a uniquely named DNS record and deletes it in an `[After(Test)]` hook. Cleanup also runs when the test fails. Do not use a production domain.
