using Kanban.Api;
using Kanban.Api.Configuration;
using Kanban.Api.Extensions;
using Kanban.Application;
using Kanban.Infrastructure;
using Kanban.Infrastructure.Realtime;

var builder = WebApplication.CreateBuilder(args);

// Articulo 4: Program.cs solo invoca las extensiones de registro de cada capa.
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi(builder.Configuration, builder.Environment);

var app = builder.Build();

await app.ApplyMigrationsAsync();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsOptions.PolicyName);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<BoardHub>(BoardHub.Route);

await app.RunAsync();
