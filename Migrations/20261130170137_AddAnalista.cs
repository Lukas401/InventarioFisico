using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovoControle.Migrations
{
    /// <inheritdoc />
    public partial class AddAnalista : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Analista",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Analista",
                table: "Maquinas");
        }
    }
}
