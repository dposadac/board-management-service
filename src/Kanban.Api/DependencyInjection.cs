using System.Reflection;
using System.Text;
using Kanban.Api.Configuration;
using Kanban.Infrastructure.Options;
using Kanban.Infrastructure.Realtime;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Kanban.Api;

/// <summary>
/// Registro de servicios de la capa Api.
/// </summary>
/// <remarks>
/// Existe para cumplir el Articulo 4: sin ella, la autenticacion, Swagger, CORS y SignalR
/// quedarian como registros sueltos en <c>Program.cs</c>, que la constitucion prohibe
/// expresamente.
/// </remarks>
public static class DependencyInjection
{
    /// <summary>
    /// Registra los servicios propios de la capa de presentacion.
    /// </summary>
    /// <param name="services">Coleccion de servicios.</param>
    /// <param name="configuration">Configuracion de la aplicacion.</param>
    /// <param name="environment">Entorno de ejecucion.</param>
    /// <returns>La misma coleccion, para encadenar.</returns>
    public static IServiceCollection AddApi(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.AddControllers();
        services.AddSignalR();
        services.AddEndpointsApiExplorer();

        services.AddCorsPolicy(configuration, environment);
        services.AddJwtAuthentication(configuration);
        services.AddOpenApiDocument();

        return services;
    }

    private static IServiceCollection AddCorsPolicy(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var options = configuration.GetSection(CorsOptions.SectionName).Get<CorsOptions>() ?? new CorsOptions();

        if (!environment.IsDevelopment() && options.AllowedOrigins.Length == 0)
        {
            throw new InvalidOperationException(
                "CORS__ALLOWEDORIGINS es obligatorio fuera de Development. " +
                "Se aborta el arranque en vez de degradar en silencio a una politica permisiva.");
        }

        services.AddCors(cors => cors.AddPolicy(CorsOptions.PolicyName, policy =>
        {
            if (environment.IsDevelopment())
            {
                // AllowAnyOrigin es incompatible con AllowCredentials por especificacion, y
                // SignalR exige credenciales. SetIsOriginAllowed es permisivo de facto y si
                // resulta compatible con el hub.
                policy.SetIsOriginAllowed(_ => true);
            }
            else
            {
                policy.WithOrigins(options.AllowedOrigins);
            }

            policy.AllowAnyHeader().AllowAnyMethod().AllowCredentials();
        }));

        return services;
    }

    private static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(bearer =>
            {
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),

                    // El margen por defecto de 5 minutos extenderia de hecho el vencimiento pactado.
                    ClockSkew = TimeSpan.FromSeconds(30),
                };

                bearer.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // La API WebSocket del navegador no permite cabeceras personalizadas en
                        // el handshake, de modo que el token viaja en el query string. Se limita
                        // a las rutas de hubs para no ampliar la superficie de exposicion.
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    },
                };
            });

        services.AddAuthorization();

        return services;
    }

    private static IServiceCollection AddOpenApiDocument(this IServiceCollection services)
    {
        services.AddSwaggerGen(swagger =>
        {
            swagger.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "FlowBoard API",
                Version = "v1",
                Description = "Backend del tablero Kanban FlowBoard.",
            });

            var scheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Pega aqui el token devuelto por POST /api/auth/login.",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = JwtBearerDefaults.AuthenticationScheme,
                },
            };

            swagger.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, scheme);
            swagger.AddSecurityRequirement(new OpenApiSecurityRequirement { [scheme] = [] });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
            {
                swagger.IncludeXmlComments(xmlPath);
            }
        });

        return services;
    }
}
