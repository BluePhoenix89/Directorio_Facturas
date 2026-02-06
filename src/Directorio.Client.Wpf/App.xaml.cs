using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Windows;

namespace Directorio.Client.Wpf;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = default!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);

        // Logging a consola (útil para la prueba técnica)
        services.AddLogging(b =>
        {
            b.ClearProviders();
            b.AddConsole();
            b.SetMinimumLevel(LogLevel.Information);
        });

        services.AddHttpClient<Api.DirectorioApiClient>((sp, client) =>
        {
            var baseUrl = configuration["Api:BaseUrl"] ?? "https://localhost:7071/";
            client.BaseAddress = new Uri(baseUrl, UriKind.Absolute);
        });

        services.AddTransient<ViewModels.PersonaFormViewModel>();

        Services = services.BuildServiceProvider();
    }
}
