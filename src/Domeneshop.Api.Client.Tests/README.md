# Domeneshop.Api.Client.Tests

Simulated TUnit tests for the Domeneshop client. TUnit uses Microsoft.Testing.Platform; use the `dotnet run` commands below rather than the old VSTest path.

## Simulated tests

The tests use `FakeDnsHttpMessageHandler` and `FakeApiHttpMessageHandler`; no Domeneshop credentials or network access are required. They cover the DNS, domains, HTTP forwards, invoices, and Dynamic DNS endpoints exposed by `IDomeneshopEndpoints`.

From the repository root:

```powershell
dotnet run --project src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj
```

Live API smoke testing is intentionally handled by the separate Playground project, not by this test project.

## Native AOT

The test project has `PublishAot` enabled. For Windows x64, publish and run the native executable from the repository root:

```powershell
dotnet publish src/Domeneshop.Api.Client.Tests/Domeneshop.Api.Client.Tests.csproj -c Release -r win-x64
& "src/Domeneshop.Api.Client.Tests/bin/Release/net11.0/win-x64/publish/Chhaugen.Domeneshop.Api.Client.Tests.exe"
```

The fake handlers use the library's source-generated JSON serializer context, so the Native AOT publish does not require reflection-based JSON serialization.
