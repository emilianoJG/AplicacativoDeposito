using AppDeposito.Control;
using AppDeposito.Core.Models;
using AppDeposito.Platforms.Android.Handlers;
using Microsoft.Extensions.Logging;
using Serilog;

namespace AppDeposito
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.ConfigureMauiHandlers(handlers =>
            {
                handlers.AddHandler(typeof(ScanEntry), typeof(ScanEntryHandler));
            });

#if DEBUG
            var apiBaseUrl = "http://localhost:5001/api/";
#else
            var apiBaseUrl = "http://192.168.1.1:2001/api/";
#endif

            builder.Services.AddSingleton<ApiSettings>(sp => new ApiSettings
            {
                BaseUrl = apiBaseUrl
            });

            // Configuración de Serilog
            Serilog.Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Seq("http://192.168.1.1:5341")
                .CreateLogger();

            builder.Logging.ClearProviders();
            builder.Logging.AddSerilog();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            
            var assembly = typeof(App).Assembly;
            //Regist services
            builder.Services.Scan(scan => scan
                .FromAssemblies(assembly)
                    .AddClasses(c => c.Where(type =>
                        type.Namespace != null &&
                        type.Namespace.StartsWith("AppDeposito")
                    ))
                    .AsMatchingInterface()
                    .WithScopedLifetime()
            );
            // 🚀 Registrar todas las Pages
            builder.Services.Scan(scan => scan
                .FromAssemblies(assembly)
                    .AddClasses(c => c.AssignableTo<ContentPage>())
                    .AsSelf()
                    .WithTransientLifetime()
            );

            // 🚀 Registrar todos los ViewModels
            builder.Services.Scan(scan => scan
                .FromAssemblies(assembly)
                    .AddClasses(c => c.Where(t =>
                        t.Name.EndsWith("ViewModel") &&
                        t.Namespace != null &&
                        t.Namespace.Contains("ViewModel")))
                    .AsSelf()
                    .WithTransientLifetime()
            );

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
