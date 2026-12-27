using Microsoft.Extensions.Configuration;

namespace Chhaugen.Domeneshop.Api.Client.Tests;

internal static class DomeneshopTestConfiguration
{
    public static IConfiguration Build() =>
        new ConfigurationBuilder()
            .AddUserSecrets(typeof(DomeneshopTestConfiguration).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();
}