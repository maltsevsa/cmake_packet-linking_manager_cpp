using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PacketLinkingManager.Migrations
{
    /// <inheritdoc />
    public partial class Version_platform_compiler_one_to_many_fixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Compilers_Versions_VersionID",
                table: "Compilers");

            migrationBuilder.DropForeignKey(
                name: "FK_Platforms_Versions_VersionID",
                table: "Platforms");

            migrationBuilder.DropIndex(
                name: "IX_Platforms_VersionID",
                table: "Platforms");

            migrationBuilder.DropIndex(
                name: "IX_Compilers_VersionID",
                table: "Compilers");

            migrationBuilder.DropColumn(
                name: "VersionID",
                table: "Platforms");

            migrationBuilder.DropColumn(
                name: "VersionID",
                table: "Compilers");

            migrationBuilder.AddColumn<int>(
                name: "CompilerID",
                table: "Versions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlatformID",
                table: "Versions",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Versions_CompilerID",
                table: "Versions",
                column: "CompilerID");

            migrationBuilder.CreateIndex(
                name: "IX_Versions_PlatformID",
                table: "Versions",
                column: "PlatformID");

            migrationBuilder.AddForeignKey(
                name: "FK_Versions_Compilers_CompilerID",
                table: "Versions",
                column: "CompilerID",
                principalTable: "Compilers",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Versions_Platforms_PlatformID",
                table: "Versions",
                column: "PlatformID",
                principalTable: "Platforms",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Versions_Compilers_CompilerID",
                table: "Versions");

            migrationBuilder.DropForeignKey(
                name: "FK_Versions_Platforms_PlatformID",
                table: "Versions");

            migrationBuilder.DropIndex(
                name: "IX_Versions_CompilerID",
                table: "Versions");

            migrationBuilder.DropIndex(
                name: "IX_Versions_PlatformID",
                table: "Versions");

            migrationBuilder.DropColumn(
                name: "CompilerID",
                table: "Versions");

            migrationBuilder.DropColumn(
                name: "PlatformID",
                table: "Versions");

            migrationBuilder.AddColumn<int>(
                name: "VersionID",
                table: "Platforms",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VersionID",
                table: "Compilers",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Platforms_VersionID",
                table: "Platforms",
                column: "VersionID");

            migrationBuilder.CreateIndex(
                name: "IX_Compilers_VersionID",
                table: "Compilers",
                column: "VersionID");

            migrationBuilder.AddForeignKey(
                name: "FK_Compilers_Versions_VersionID",
                table: "Compilers",
                column: "VersionID",
                principalTable: "Versions",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Platforms_Versions_VersionID",
                table: "Platforms",
                column: "VersionID",
                principalTable: "Versions",
                principalColumn: "ID");
        }
    }
}
