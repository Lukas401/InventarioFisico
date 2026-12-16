using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovoControle.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ServiceTag",
                table: "Maquinas",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Patrimonio",
                table: "Maquinas",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Hostname",
                table: "Maquinas",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Maquinas_Hostname",
                table: "Maquinas",
                column: "Hostname",
                unique: true,
                filter: "[Hostname] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Maquinas_Patrimonio",
                table: "Maquinas",
                column: "Patrimonio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Maquinas_ServiceTag",
                table: "Maquinas",
                column: "ServiceTag",
                unique: true,
                filter: "[ServiceTag] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Maquinas_Hostname",
                table: "Maquinas");

            migrationBuilder.DropIndex(
                name: "IX_Maquinas_Patrimonio",
                table: "Maquinas");

            migrationBuilder.DropIndex(
                name: "IX_Maquinas_ServiceTag",
                table: "Maquinas");

            migrationBuilder.AlterColumn<string>(
                name: "ServiceTag",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Patrimonio",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Hostname",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
