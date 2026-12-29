using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Soenneker.AlphaVantage.Runners.OpenApiClient.Utils.Abstract;

namespace Soenneker.AlphaVantage.Runners.OpenApiClient.Tests;

public sealed class AlphaVantageOpenApiClientRunnerTests
{
    [Test]
    public async Task RefusesPartialCatalogBeforeRegeneration()
    {
        string path = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(path, """
                {"tools":[{"name":"GLOBAL_QUOTE","inputSchema":{"type":"object"},"outputSchema":{"type":"object"}}],"nextCursor":"more"}
                """);
            var config = new ConfigurationManager { ["AlphaVantage:ToolsFile"] = path, ["AlphaVantage:OutputDirectory"] = Path.GetDirectoryName(path) };
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IConfiguration>(config);
            services.SetupIoC();
            await using var provider = services.BuildServiceProvider();
            var runner = provider.GetRequiredService<IFileOperationsUtil>();
            await Assert.That(() => runner.Process().AsTask()).Throws<InvalidOperationException>().WithMessageContaining("Incomplete Alpha Vantage");
        }
        finally
        {
            File.Delete(path);
        }
    }
}
