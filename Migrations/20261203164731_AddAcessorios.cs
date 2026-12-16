using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovoControle.Migrations
{
    /// <inheritdoc />
    public partial class AddAcessorios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Acessorios",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Acessorios",
                table: "Maquinas");
        }
    }
}
