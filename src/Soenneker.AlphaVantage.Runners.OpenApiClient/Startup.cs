using System;
using Soenneker.Git.Util.Abstract;
using Microsoft.Extensions.DependencyInjection;
using Soenneker.Kiota.Util.Registrars;
using Soenneker.Managers.Runners.Registrars;
using Soenneker.OpenApi.Converters.Mcp.Registrars;
using Soenneker.AlphaVantage.Runners.OpenApiClient.Utils;
using Soenneker.AlphaVantage.Runners.OpenApiClient.Utils.Abstract;

namespace Soenneker.AlphaVantage.Runners.OpenApiClient;

/// <summary>
/// Console type startup
/// </summary>
public static class Startup
{
    // This method gets called by the runtime. Use this method to add services to the container.
    public static void ConfigureServices(IServiceCollection services)
    {
        services.SetupIoC();
    }

    public static IServiceCollection SetupIoC(this IServiceCollection services)
    {
        services.AddHostedService<ConsoleHostedService>()
                .AddSingleton<Func<IGitUtil>>(provider => () => provider.GetRequiredService<IGitUtil>())
                .AddSingleton<IFileOperationsUtil, FileOperationsUtil>()
                .AddRunnersManagerAsSingleton()
                .AddMcpOpenApiConverterAsSingleton()
                .AddKiotaUtilAsSingleton();

        return services;
    }
}
