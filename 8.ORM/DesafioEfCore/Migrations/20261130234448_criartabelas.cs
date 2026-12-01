using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesafioEfCore.Migrations
{
    public partial class criartabelas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    ClienteId = table.Column<int>(name: "Cliente Id", type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeCliente = table.Column<string>(name: "Nome Cliente", type: "nvarchar(max)", nullable: true),
                    EmailCliente = table.Column<string>(name: "Email Cliente", type: "nvarchar(max)", nullable: true),
                    TelefoneCliente = table.Column<string>(name: "Telefone Cliente", type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.ClienteId);
                });

            migrationBuilder.CreateTable(
                name: "Jogos",
                columns: table => new
                {
                    JogoId = table.Column<int>(name: "Jogo Id", type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomedoJogo = table.Column<string>(name: "Nome do Jogo", type: "nvarchar(max)", nullable: true),
                    GênerodoJogo = table.Column<string>(name: "Gênero do Jogo", type: "nvarchar(max)", nullable: true),
                    PlataformadoJogo = table.Column<string>(name: "Plataforma do Jogo", type: "nvarchar(max)", nullable: true),
                    DisponibilidadedoJogo = table.Column<string>(name: "Disponibilidade do Jogo", type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jogos", x => x.JogoId);
                });

            migrationBuilder.CreateTable(
                name: "Alugueis",
                columns: table => new
                {
                    AlugueisId = table.Column<int>(name: "Alugueis Id", type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataAluguel = table.Column<DateTime>(name: "Data Aluguel", type: "datetime2", nullable: false),
                    DataDevolução = table.Column<DateTime>(name: "Data Devolução", type: "datetime2", nullable: false),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    JogosId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alugueis", x => x.AlugueisId);
                    table.ForeignKey(
                        name: "FK_Alugueis_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Cliente Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Alugueis_Jogos_JogosId",
                        column: x => x.JogosId,
                        principalTable: "Jogos",
                        principalColumn: "Jogo Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alugueis_ClienteId",
                table: "Alugueis",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Alugueis_JogosId",
                table: "Alugueis",
                column: "JogosId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alugueis");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "Jogos");
        }
    }
}
