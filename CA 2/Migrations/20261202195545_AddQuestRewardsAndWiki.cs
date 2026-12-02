using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CA_2.Migrations
{
    /// <inheritdoc />
    public partial class AddQuestRewardsAndWiki : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WikiUrl",
                table: "Quests",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "QuestReputationRewards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    QuestId = table.Column<int>(type: "integer", nullable: false),
                    TraderId = table.Column<int>(type: "integer", nullable: false),
                    ReputationChange = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestReputationRewards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestReputationRewards_Quests_QuestId",
                        column: x => x.QuestId,
                        principalTable: "Quests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuestUnlocks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    QuestId = table.Column<int>(type: "integer", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestUnlocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestUnlocks_Quests_QuestId",
                        column: x => x.QuestId,
                        principalTable: "Quests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuestReputationRewards_QuestId_TraderId",
                table: "QuestReputationRewards",
                columns: new[] { "QuestId", "TraderId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuestUnlocks_QuestId_ItemId",
                table: "QuestUnlocks",
                columns: new[] { "QuestId", "ItemId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuestReputationRewards");

            migrationBuilder.DropTable(
                name: "QuestUnlocks");

            migrationBuilder.DropColumn(
                name: "WikiUrl",
                table: "Quests");
        }
    }
}
