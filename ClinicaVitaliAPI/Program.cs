using Microsoft.EntityFrameworkCore;
using ClinicaVitaliAPI.Data;
using ClinicaVitaliAPI.Services;
using ClinicaVitaliAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(opciones =>
    {
        
        opciones.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// conexión a la base de datos en msql
var cadenaConexion = builder.Configuration.GetConnectionString("MySQL");
builder.Services.AddDbContext<AppDbContext>(opciones =>
    opciones.UseMySql(cadenaConexion, ServerVersion.AutoDetect(cadenaConexion)));

// registro de servicios
builder.Services.AddScoped<PacienteService>();
builder.Services.AddScoped<MedicoService>();
builder.Services.AddScoped<CitaMedicaService>();
builder.Services.AddScoped<HistorialClinicoService>();

// swagger con soporte para Basic Auth
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Clínica Vitali API", Version = "v1" });

    c.AddSecurityDefinition("basicAuth", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "basic",
        Description = "Ingrese su usuario y contraseña"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "basicAuth"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// creo las tablas automáticamente si no existen
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();

// el middleware de autenticación va antes que los controllers
app.UseMiddleware<AutenticacionBasicaMiddleware>();

app.MapControllers();

app.Run();