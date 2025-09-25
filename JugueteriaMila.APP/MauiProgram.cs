using Microsoft.Extensions.Logging;
using Microsoft.Maui.Devices; // DeviceInfo
using JugueteriaMila.APP.Services;

namespace JugueteriaMila.APP
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // =========================================
            // BaseAddress de la API según build:
            // - DEBUG (desarrollo):
            //      * Windows: https://localhost:7080/
            //      * Android emulador: http://10.0.2.2:5173/
            // - RELEASE (producción/Somee):
            //      * https://**tusitio**.somee.com/
            // =========================================
#if DEBUG
            string apiBase = DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5173/"
                : "https://localhost:7080/";
#else
            string apiBase = "https://**tusitio**.somee.com/"; // ← reemplazar al publicar
#endif

            builder.Services.AddScoped(_ => new HttpClient
            {
                BaseAddress = new Uri(apiBase)
            });

            // ============================
            // Servicios HTTP
            // ============================
            // ¡Línea agregada para resolver el error!
            builder.Services.AddScoped<ApiClient>();

            builder.Services.AddScoped<UsuariosService>();
            builder.Services.AddScoped<JuguetesService>();

            // ============================
            // Auth / Estado
            // ============================
            builder.Services.AddSingleton<LoginState>();
            builder.Services.AddScoped<AuthService>();

            return builder.Build();
        }
    }
}