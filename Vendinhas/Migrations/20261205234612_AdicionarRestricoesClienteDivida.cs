using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vendinhas.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarRestricoesClienteDivida : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Dividas_ClientId",
                table: "Dividas",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_CPF",
                table: "Clientes",
                column: "CPF",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Dividas_Clientes_ClientId",
                table: "Dividas",
                column: "ClientId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dividas_Clientes_ClientId",
                table: "Dividas");

            migrationBuilder.DropIndex(
                name: "IX_Dividas_ClientId",
                table: "Dividas");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_CPF",
                table: "Clientes");
        }
    }
}
