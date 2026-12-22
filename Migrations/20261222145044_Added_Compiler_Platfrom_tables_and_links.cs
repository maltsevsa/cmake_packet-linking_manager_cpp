using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PacketLinkingManager.Migrations
{
    /// <inheritdoc />
    public partial class Added_Compiler_Platfrom_tables_and_links : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Compiler",
                table: "Versions");

            migrationBuilder.DropColumn(
                name: "Platform",
                table: "Versions");

            migrationBuilder.CreateTable(
                name: "Compilers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    VersionID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Compilers", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Compilers_Versions_VersionID",
                        column: x => x.VersionID,
                        principalTable: "Versions",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Platforms",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    VersionID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platforms", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platforms_Versions_VersionID",
                        column: x => x.VersionID,
                        principalTable: "Versions",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Compilers_VersionID",
                table: "Compilers",
                column: "VersionID");

            migrationBuilder.CreateIndex(
                name: "IX_Platforms_VersionID",
                table: "Platforms",
                column: "VersionID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Compilers");

            migrationBuilder.DropTable(
                name: "Platforms");

            migrationBuilder.AddColumn<string>(
                name: "Compiler",
                table: "Versions",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Platform",
                table: "Versions",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
