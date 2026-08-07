using System.Text;
using Kanban.Api;
using Kanban.Api.Configuration;
using Kanban.Application;
using Kanban.Infrastructure;
using Kanban.Infrastructure.Auth;
using Kanban.Infrastructure.Options;
using Kanban.Infrastructure.Realtime;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi(builder.Configuration, builder.Environment);

const string permissiveCors = "flowboard-permissive";

builder.Services.AddCors(options => options.AddPolicy(
    permissiveCors,
    policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException(
        $"Falta la seccion de configuracion '{JwtOptions.SectionName}'.");

if (Encoding.UTF8.GetByteCount(jwtOptions.Secret) < JwtOptions.MinimumSecretBytes)
{
    throw new InvalidOperationException(
        $"La clave 'Jwt:Secret' debe tener al menos {JwtOptions.MinimumSecretBytes} bytes. " +
        "Definala con la variable de entorno Jwt__Secret.");
}

builder.Services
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
                context.Response.Headers.WWWAuthenticate = "Bearer";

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

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Flowboard Backend API",
        Version = "v1",
        Description = "Gestion del ciclo de vida de proyectos agiles (HU-001).",
    });

    options.TagActionsBy(api => new[]
    {
        api.RelativePath?.Split('/').Skip(1).FirstOrDefault() ?? "default",
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token JWT en la cabecera Authorization. Unica via aceptada: " +
                      "un token enviado por query string, cuerpo o cookie se ignora.",
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer",
                },
            },
            Array.Empty<string>()
        },
    });
});

var app = builder.Build();

app.UseCors(CorsOptions.PolicyName);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Board BackEnd v1"));
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<BoardHub>(BoardHub.Route);

await app.RunAsync();

/// <summary>
/// Punto de entrada de la Api.
/// </summary>
public partial class Program
{
    /// <summary>
    /// Escribe un cuerpo de error con el formato estandar de la Api (FR-026).
    /// </summary>
    private static Task WriteApiErrorAsync(
        HttpResponse response,
        int statusCode,
        string error,
        string message)
    {
        response.StatusCode = statusCode;

        return response.WriteAsJsonAsync(
            new ApiError(statusCode, error, message, Details: null),
            options: null,
            contentType: "application/json");
    }
}
