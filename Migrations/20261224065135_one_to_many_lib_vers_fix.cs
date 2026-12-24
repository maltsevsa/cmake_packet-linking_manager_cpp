using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PacketLinkingManager.Migrations
{
    /// <inheritdoc />
    public partial class one_to_many_lib_vers_fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Versions_Libraries_LibraryID",
                table: "Versions");

            migrationBuilder.AlterColumn<int>(
                name: "LibraryID",
                table: "Versions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Versions_Libraries_LibraryID",
                table: "Versions",
                column: "LibraryID",
                principalTable: "Libraries",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Versions_Libraries_LibraryID",
                table: "Versions");

            migrationBuilder.AlterColumn<int>(
                name: "LibraryID",
                table: "Versions",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddForeignKey(
                name: "FK_Versions_Libraries_LibraryID",
                table: "Versions",
                column: "LibraryID",
                principalTable: "Libraries",
                principalColumn: "ID");
        }
    }
}
