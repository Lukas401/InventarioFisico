using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovoControle.Migrations
{
    /// <inheritdoc />
    public partial class AddNovosCamposMaquina : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Tipo",
                table: "Maquinas",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Maquinas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataUltimaAtualizacao",
                table: "Maquinas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observacao",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Maquinas");

            migrationBuilder.DropColumn(
                name: "DataUltimaAtualizacao",
                table: "Maquinas");

            migrationBuilder.DropColumn(
                name: "Observacao",
                table: "Maquinas");

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
