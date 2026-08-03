using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kanban.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialUsers : Migration
    {
        // Identificadores y hashes precomputados como literales: es lo que hace la migracion
        // reproducible en cualquier maquina (R-002). Calcularlos en tiempo de ejecucion
        // produciria un resultado distinto en cada base de datos.
        //
        // ADVERTENCIA: los hashes se derivaron con HASHING__PEPPER = "pepper-de-desarrollo-flowboard".
        // Cambiar el pepper despues de aplicar esta migracion impide autenticarse a ambos
        // usuarios: el sintoma es un 401 sistematico con credenciales correctas. Rotarlo exige
        // una nueva migracion de semilla con hashes recalculados.
        private static readonly Guid AdminId = new("8f3a1c52-6d47-4b9e-a1f0-2c5b7e9d4a68");
        private static readonly Guid DemoUserId = new("b27e4d91-3f85-4a6c-9e12-7d0a5c8f3b41");
        private static readonly DateTimeOffset SeededAt = new(2026, 8, 1, 0, 0, 0, TimeSpan.Zero);

        private const string AdminPasswordHash = "$2a$12$LotJG7nQVg57Gb68Yf5xMO2r2xkfhqt2Fku./dd7gsy5nfrhkwf1y";
        private const string DemoUserPasswordHash = "$2a$12$CZwmZSlatnFSQnfCYBIGOefe8NqDeRw/cmAndGkPvUMWpje659TG.";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "email", "display_name", "password_hash", "created_at" },
                values: new object[,]
                {
                    { AdminId, "admin@flowboard.com", "Administrador", AdminPasswordHash, SeededAt },
                    { DemoUserId, "user@flowboard.com", "Usuario Demo", DemoUserPasswordHash, SeededAt },
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "users", keyColumn: "id", keyValue: AdminId);
            migrationBuilder.DeleteData(table: "users", keyColumn: "id", keyValue: DemoUserId);
        }
    }
}
