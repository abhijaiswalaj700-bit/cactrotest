using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace cactro_api.Data.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Releases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AdditionalInfo = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Releases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReleaseSteps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReleaseId = table.Column<int>(type: "integer", nullable: false),
                    StepIndex = table.Column<int>(type: "integer", nullable: false),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReleaseSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReleaseSteps_Releases_ReleaseId",
                        column: x => x.ReleaseId,
                        principalTable: "Releases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Releases",
                columns: new[] { "Id", "AdditionalInfo", "Date", "Name" },
                values: new object[,]
                {
                    { 1, "First stable release", new DateTime(2022, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Version 1.0.1" },
                    { 2, "Bug fixes", new DateTime(2022, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Version 1.0.2" },
                    { 3, "New features added", new DateTime(2022, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Version 1.1.0" },
                    { 4, "Beta release", new DateTime(2022, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Version 2 (beta)" }
                });

            migrationBuilder.InsertData(
                table: "ReleaseSteps",
                columns: new[] { "Id", "IsCompleted", "ReleaseId", "StepIndex" },
                values: new object[,]
                {
                    { 1, true, 1, 0 },
                    { 2, true, 1, 1 },
                    { 3, true, 1, 2 },
                    { 4, true, 1, 3 },
                    { 5, true, 1, 4 },
                    { 6, true, 1, 5 },
                    { 7, true, 1, 6 },
                    { 8, true, 1, 7 },
                    { 9, true, 2, 0 },
                    { 10, true, 2, 1 },
                    { 11, true, 2, 2 },
                    { 12, true, 2, 3 },
                    { 13, true, 2, 4 },
                    { 14, true, 2, 5 },
                    { 15, true, 2, 6 },
                    { 16, true, 2, 7 },
                    { 17, true, 3, 0 },
                    { 18, true, 3, 1 },
                    { 19, true, 3, 2 },
                    { 20, true, 3, 3 },
                    { 21, false, 3, 4 },
                    { 22, false, 3, 5 },
                    { 23, false, 3, 6 },
                    { 24, false, 3, 7 },
                    { 25, false, 4, 0 },
                    { 26, false, 4, 1 },
                    { 27, false, 4, 2 },
                    { 28, false, 4, 3 },
                    { 29, false, 4, 4 },
                    { 30, false, 4, 5 },
                    { 31, false, 4, 6 },
                    { 32, false, 4, 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReleaseSteps_ReleaseId",
                table: "ReleaseSteps",
                column: "ReleaseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReleaseSteps");

            migrationBuilder.DropTable(
                name: "Releases");
        }
    }
}
