using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CA_2.Migrations
{
    /// <inheritdoc />
    public partial class AddHideoutManager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HideoutStations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ImagePath = table.Column<string>(type: "text", nullable: true),
                    IsDisabled = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HideoutStations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HideoutUpgrades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    StationId = table.Column<int>(type: "integer", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HideoutUpgrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HideoutUpgrades_HideoutStations_StationId",
                        column: x => x.StationId,
                        principalTable: "HideoutStations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlayerHideoutProgress",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    StationId = table.Column<int>(type: "integer", nullable: false),
                    CurrentLevel = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerHideoutProgress", x => x.Id);
                    table.CheckConstraint("CK_PlayerHideoutProgress_CurrentLevel", "\"CurrentLevel\" >= 0");
                    table.ForeignKey(
                        name: "FK_PlayerHideoutProgress_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlayerHideoutProgress_HideoutStations_StationId",
                        column: x => x.StationId,
                        principalTable: "HideoutStations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HideoutRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SourceId = table.Column<int>(type: "integer", nullable: false),
                    UpgradeId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HideoutRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HideoutRequirements_HideoutUpgrades_UpgradeId",
                        column: x => x.UpgradeId,
                        principalTable: "HideoutUpgrades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HideoutRequirements_UpgradeId_SourceId",
                table: "HideoutRequirements",
                columns: new[] { "UpgradeId", "SourceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HideoutUpgrades_StationId_Level",
                table: "HideoutUpgrades",
                columns: new[] { "StationId", "Level" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlayerHideoutProgress_StationId",
                table: "PlayerHideoutProgress",
                column: "StationId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerHideoutProgress_UserId_StationId",
                table: "PlayerHideoutProgress",
                columns: new[] { "UserId", "StationId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HideoutRequirements");

            migrationBuilder.DropTable(
                name: "PlayerHideoutProgress");

            migrationBuilder.DropTable(
                name: "HideoutUpgrades");

            migrationBuilder.DropTable(
                name: "HideoutStations");
        }
    }
}
