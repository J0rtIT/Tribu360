using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tribu360.Web.Data.Migrations.Sqlite
{
    /// <inheritdoc />
    public partial class Correcciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AmountUsd",
                table: "Payments",
                type: "REAL",
                precision: 14,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "RateVesPerUsd",
                table: "Payments",
                type: "REAL",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Key",
                table: "MembershipPlans",
                type: "TEXT",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ExchangeRates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    VesPerUsd = table.Column<double>(type: "REAL", precision: 18, scale: 4, nullable: false),
                    Source = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    RecordedById = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExchangeRates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Body = table.Column<string>(type: "TEXT", maxLength: 400, nullable: true),
                    Link = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Planes creados antes de que existiera la clave: se les asigna la clave de appsettings por su nombre,
            // así siguen ligados a las membresías y la sincronización los actualiza en lugar de duplicarlos.
            migrationBuilder.Sql(@"UPDATE ""MembershipPlans"" SET ""Key"" = CASE ""Name"" WHEN 'Básico' THEN 'basico' WHEN 'Máquina' THEN 'maquina' WHEN 'Evolution 360' THEN 'evolution-360' ELSE 'plan-' || ""Id"" END WHERE ""Key"" = '';");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipPlans_Key",
                table: "MembershipPlans",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRates_Date",
                table: "ExchangeRates",
                column: "Date",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId_ReadAt_CreatedAt",
                table: "Notifications",
                columns: new[] { "UserId", "ReadAt", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExchangeRates");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_MembershipPlans_Key",
                table: "MembershipPlans");

            migrationBuilder.DropColumn(
                name: "AmountUsd",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "RateVesPerUsd",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Key",
                table: "MembershipPlans");
        }
    }
}
