using System.Reflection;
using System.Text;
using Kanban.Api.Configuration;
using Kanban.Application.DTOs;
using Kanban.Infrastructure.Auth;
using Kanban.Infrastructure.Realtime;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Kanban.Api;

/// <summary>
/// Registro de servicios de la capa Api.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Categoria de log para los rechazos del esquema Bearer.
    /// </summary>
    private const string _authenticationLoggerCategory = "Kanban.Api.Authentication";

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

        services.AddCorsPolicy(configuration, environment);

        return services;
    }

    private static IServiceCollection AddJwtBearerAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                $"Falta la seccion de configuracion '{JwtOptions.SectionName}'.");

        if (Encoding.UTF8.GetByteCount(jwtOptions.Secret) < JwtOptions.MinimumSecretBytes)
        {
            throw new InvalidOperationException(
                $"La clave 'Jwt:Secret' debe tener al menos {JwtOptions.MinimumSecretBytes} bytes. " +
                "Definala con la variable de entorno Jwt__Secret.");
        }

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();

                        // El handler ya dejo en context.Error/ErrorDescription el motivo exacto del
                        // rechazo (firma, issuer, audiencia, expiracion). Reconstruimos la cabecera
                        // en lugar de escribir "Bearer" a secas, porque al llamar a HandleResponse()
                        // el handler ya no la va a componer y ese diagnostico se perderia.
                        context.Response.Headers.WWWAuthenticate = BuildChallengeHeader(context);

                        if (context.AuthenticateFailure is not null)
                        {
                            context.HttpContext.RequestServices
                                .GetRequiredService<ILoggerFactory>()
                                .CreateLogger(_authenticationLoggerCategory)
                                .LogWarning(
                                    context.AuthenticateFailure,
                                    "Token Bearer rechazado en {Method} {Path}.",
                                    context.Request.Method,
                                    context.Request.Path);
                        }

                        await WriteApiErrorAsync(
                            context.Response,
                            StatusCodes.Status401Unauthorized,
                            "Unauthorized",
                            "No esta autenticado. Envie un token valido en la cabecera Authorization.")
                            .ConfigureAwait(false);
                    },
                    OnForbidden = context => WriteApiErrorAsync(
                        context.Response,
                        StatusCodes.Status403Forbidden,
                        "Forbidden",
                        "No tiene permisos para realizar esta operacion."),
                };
            });

        return services;
    }

    /// <summary>
    /// Compone la cabecera <c>WWW-Authenticate</c> del reto Bearer conservando el motivo del
    /// rechazo, con el formato de RFC 6750 seccion 3.
    /// <para>
    /// <c>Error</c> y <c>ErrorDescription</c> solo vienen rellenos si el handler tiene activo
    /// <c>IncludeErrorDetails</c> (su valor por defecto). Si el operador lo desactiva para no
    /// exponer detalles, aqui salen nulos y la cabecera queda en un <c>Bearer</c> escueto: se
    /// respeta esa decision en vez de forzar el detalle por nuestra cuenta.
    /// </para>
    /// </summary>
    private static string BuildChallengeHeader(JwtBearerChallengeContext context)
    {
        if (string.IsNullOrEmpty(context.Error))
        {
            return JwtBearerDefaults.AuthenticationScheme;
        }

        var header = new StringBuilder(JwtBearerDefaults.AuthenticationScheme)
            .Append(" error=\"")
            .Append(EscapeQuotedString(context.Error))
            .Append('"');

        if (!string.IsNullOrEmpty(context.ErrorDescription))
        {
            header
                .Append(", error_description=\"")
                .Append(EscapeQuotedString(context.ErrorDescription))
                .Append('"');
        }

        if (!string.IsNullOrEmpty(context.ErrorUri))
        {
            header
                .Append(", error_uri=\"")
                .Append(EscapeQuotedString(context.ErrorUri))
                .Append('"');
        }

        return header.ToString();
    }

    /// <summary>
    /// Escapa un valor para incrustarlo en un <c>quoted-string</c> de cabecera HTTP (RFC 9110
    /// seccion 5.6.4). Las descripciones de error incluyen mensajes de excepcion, y una comilla
    /// sin escapar dentro de una de ellas romperia el parseo de toda la cabecera.
    /// </summary>
    private static string EscapeQuotedString(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
             .Replace("\"", "\\\"", StringComparison.Ordinal);

    /// <summary>
    /// Escribe un cuerpo de error con el formato estandar de la Api (FR-026).
    /// <para>
    /// Duplica en pequeno lo que hace <see cref="ApiExceptionHandler"/>, y no por descuido: los
    /// rechazos del esquema de autenticacion ocurren ANTES de que exista una excepcion, asi que no
    /// pasan por el manejador de excepciones. Sin esto, el 401 saldria con el cuerpo vacio y seria
    /// la unica respuesta de la Api que no respeta el contrato de error.
    /// </para>
    /// </summary>
    private static Task WriteApiErrorAsync(
        HttpResponse response,
        int statusCode,
        string error,
        string message)
    {
        response.StatusCode = statusCode;

        return response.WriteAsJsonAsync(
            new ApiErrorResponse
            {
                Status = statusCode,
                Error = error,
                Message = message,
            },
            options: null,
            contentType: "application/json");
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
                Description = "Pega aqui un token JWT valido (emitido fuera de esta Api; no hay endpoint de login en el alcance actual).",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = JwtBearerDefaults.AuthenticationScheme,
                },
            };

            swagger.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, scheme);
            swagger.AddSecurityRequirement(new OpenApiSecurityRequirement { [scheme] = [] });

            // FR-024: operationId en camelCase orientado a la accion (createTask, listTasks,
            // updateTask, deleteTask), derivado del nombre del metodo de accion (CreateTask,
            // ListTasks, UpdateTask, DeleteTask).
            swagger.CustomOperationIds(apiDescription =>
            {
                var actionName = apiDescription.ActionDescriptor.RouteValues["action"];
                return actionName is null ? null : char.ToLowerInvariant(actionName[0]) + actionName[1..];
            });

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
