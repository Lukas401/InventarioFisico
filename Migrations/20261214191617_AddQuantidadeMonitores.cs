using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovoControle.Migrations
{
    /// <inheritdoc />
    public partial class AddQuantidadeMonitores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuantidadeMonitores",
                table: "Maquinas",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuantidadeMonitores",
                table: "Maquinas");
        }
    }
}
