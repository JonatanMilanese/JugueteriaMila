using JugueteriaMila.API.Data;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================
// EF Core SQL Server
// ============================
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ============================
// Controllers + Swagger
// ============================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ============================
// CORS (App MAUI / WebView / móvil)
// Dominio de Somee
// ============================
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowApp", p => p
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .WithOrigins(
            // Desarrollo local
            "https://localhost:7080",   // API local HTTPS (Windows)
            "http://localhost:5173",    // API local HTTP  (Windows)
            "http://10.0.2.2:5173",     // Emulador Android -> host (Por las dudas)

            // Producción (Somee) - Por seguridad no pongo el sitio, igual que las cadenas de coexion estan sin datos:
            "https://**tusitio**.somee.com"
        ));
});

// ============================
// Forwarded Headers (Somee/IIS)
// Asegura que Request.Scheme sea https cuando hay proxy
// ============================
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

var app = builder.Build();

// ============================
// Log de entorno y PublicBaseUrl
// ============================
var publicBaseUrl = builder.Configuration["PublicBaseUrl"] ?? "(sin PublicBaseUrl)";
app.Logger.LogInformation("ENV={Env} | PublicBaseUrl={Url}",
    app.Environment.EnvironmentName, publicBaseUrl);

// ============================
// Swagger (En producción
// para pruebas iniciales en Somee)
// ============================
app.UseSwagger();
app.UseSwaggerUI();

// ============================
// Redirección HTTPS (Somee sirve HTTPS;
// mantener activado es correcto)
// ============================
app.UseHttpsRedirection();

// ============================
// Static Files (wwwroot/images/...)
// ============================
app.UseStaticFiles();

// ============================
// Forwarded Headers (Debe ir antes de CORS por si hay headers de proxy)
// ============================
app.UseForwardedHeaders();

// ============================
// CORS
// ============================
app.UseCors("AllowApp");

app.MapControllers();

// ============================
// Seed/Inicialización (idempotente)
// - Usa EnsureCreated adentro (sin migraciones)
// - Normaliza rutas de imágenes si hace falta
// ============================
await SeedData.InitializeAsync(app.Services, builder.Configuration);

app.Run();
