using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiExtra.Migrations
{
    /// <inheritdoc />
    public partial class AtualizadoIdColuna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "Usuários",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Usuários",
                newName: "UsuarioId");
        }
    }
}
