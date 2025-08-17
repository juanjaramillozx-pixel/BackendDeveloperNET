using BackendDeveloperNET;
using BackendDeveloperNET.Data;
using BackendDeveloperNET.Middleware;
using BackendDeveloperNET.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Polly;
using System.Text;
using Xunit.Sdk;
using Microsoft.AspNetCore.Identity;
using BackendDeveloperNET.Models;
using Microsoft.AspNetCore.Mvc.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

bool pruebasCompletadasConExito = EjecutarPruebas();

if (!pruebasCompletadasConExito)
{
    Console.WriteLine("❌ Alguna prueba falló, deteniendo la ejecución de la API.");
    return; // Detener la ejecución de la API si las pruebas fallan
}

 
// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BackendDeveloperNET",
        Version = "v1",
        Description = "EMI",
    });

    // 🔒 Configuración para JWT en Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese el token JWT así: Bearer {token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// JWT Auth
var jwtSection = builder.Configuration.GetSection("Jwt");
var issuer = jwtSection["Issuer"];
var audience = jwtSection["Audience"];
var key = jwtSection["Key"]!;

// Primera vez (correcto):
builder.Services.AddDbContext<EmployeeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeDb")));

// Registrar Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<EmployeeDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization();

// Registro de servicios personalizados
builder.Services.AddScoped<IUserService, InMemoryUserService>();
builder.Services.AddScoped<ITokenService, TokenService>();


builder.Services.AddHttpClient();
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAllOrigins",
//        builder =>
//        {
//            builder.AllowAnyOrigin()
//                   .AllowAnyMethod()
//                   .AllowAnyHeader();
//        });
//});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});



var app = builder.Build();

app.UseSwagger(options =>
{
    options.SerializeAsV2 = true;
});


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/error"); // opcional, un endpoint para manejar errores
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Api Backend");
        c.RoutePrefix = string.Empty;
    });
}
//app.UseCors("AllowAllOrigins");
//app.Use(async (context, next) =>
//{
//    await next.Invoke();

//    if (context.Response.StatusCode == 404)
//    {
//        Console.WriteLine("Not Found: " + context.Request.Path);
//    }
//});

app.UseRouting();
app.UseCors("AllowAll");          
app.UseRequestLogging();          
app.UseHttpsRedirection();
app.UseAuthentication();          
app.UseAuthorization();   
app.MapControllers();
var serviceProvider = app.Services.GetRequiredService<IActionDescriptorCollectionProvider>();

Console.WriteLine("📌 Endpoints registrados en la aplicación:\n");

foreach (var endpoint in serviceProvider.ActionDescriptors.Items)
{
    Console.WriteLine($"👉 {endpoint.DisplayName}");
}
app.Run();

static bool EjecutarPruebas()
{
    Console.WriteLine("\n🔎 Ejecutando pruebas de arquitectura...\n");

    var testClass = new ArquitecturaApiTests();
    bool pruebasExitosas = true;

    pruebasExitosas &= EjecutarTest(() => testClass.Controladores_Deben_Terminar_Con_Controller_Y_Estar_En_El_Namespace_Correcto(), "Controladores_Deben_Terminar_Con_Controller_Y_Estar_En_El_Namespace_Correcto");
    pruebasExitosas &= EjecutarTest(() => testClass.Controladores_No_Deben_Depender_De_Infraestructura(), "Controladores_No_Deben_Depender_De_Infraestructura");
    pruebasExitosas &= EjecutarTest(() => testClass.ValidarNombresMetodosControladores(), "ValidarNombresMetodosControladores");
    pruebasExitosas &= EjecutarTest(() => testClass.ValidarMetodosHTTP(), "ValidarMetodosHTTP");
    pruebasExitosas &= EjecutarTest(() => testClass.ValidarDependenciasControladores(), "ValidarDependenciasControladores");
    pruebasExitosas &= EjecutarTest(() => testClass.ValidarRutasMetodos(), "ValidarRutasMetodos");
    pruebasExitosas &= EjecutarTest(() => testClass.ValidarFormatoRespuestas(), "ValidarFormatoRespuestas");
    pruebasExitosas &= EjecutarTest(() => testClass.ValidarControladoresSinLogicaDeNegocio(), "ValidarControladoresSinLogicaDeNegocio");
    Console.WriteLine("\n✅ Pruebas completadas.\n");
    return pruebasExitosas;
}

// Método para ejecutar cada prueba individualmente
static bool EjecutarTest(Action test, string nombreTest)
{
    try
    {
        test();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ {nombreTest} PASSED");
        return true;
    }
    catch (XunitException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"❌ {nombreTest} FAILED - {ex.Message}");
        return false;
    }
    finally
    {
        Console.ResetColor();
    }
}