using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PacketLinkingManager.Migrations
{
    /// <inheritdoc />
    public partial class project_depends_on_versions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Libraries_Projects_ProjectID",
                table: "Libraries");

            migrationBuilder.DropIndex(
                name: "IX_Libraries_ProjectID",
                table: "Libraries");

            migrationBuilder.DropColumn(
                name: "ProjectID",
                table: "Libraries");

            migrationBuilder.AddColumn<int>(
                name: "ProjectID",
                table: "Versions",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Versions_ProjectID",
                table: "Versions",
                column: "ProjectID");

            migrationBuilder.AddForeignKey(
                name: "FK_Versions_Projects_ProjectID",
                table: "Versions",
                column: "ProjectID",
                principalTable: "Projects",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Versions_Projects_ProjectID",
                table: "Versions");

            migrationBuilder.DropIndex(
                name: "IX_Versions_ProjectID",
                table: "Versions");

            migrationBuilder.DropColumn(
                name: "ProjectID",
                table: "Versions");

            migrationBuilder.AddColumn<int>(
                name: "ProjectID",
                table: "Libraries",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Libraries_ProjectID",
                table: "Libraries",
                column: "ProjectID");

            migrationBuilder.AddForeignKey(
                name: "FK_Libraries_Projects_ProjectID",
                table: "Libraries",
                column: "ProjectID",
                principalTable: "Projects",
                principalColumn: "ID");
        }
    }
}
