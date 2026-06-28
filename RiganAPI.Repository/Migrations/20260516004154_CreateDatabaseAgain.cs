using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiganAPI.Repository.Migrations
{
    /// <inheritdoc />
    public partial class CreateDatabaseAgain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_USUARIO_EMPRESA_EmpresaId",
                table: "USUARIO");

            migrationBuilder.AddForeignKey(
                name: "FK_USUARIO_EMPRESA_EmpresaId",
                table: "USUARIO",
                column: "EmpresaId",
                principalTable: "EMPRESA",
                principalColumn: "ID_EMPRESA",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_USUARIO_EMPRESA_EmpresaId",
                table: "USUARIO");

            migrationBuilder.AddForeignKey(
                name: "FK_USUARIO_EMPRESA_EmpresaId",
                table: "USUARIO",
                column: "EmpresaId",
                principalTable: "EMPRESA",
                principalColumn: "ID_EMPRESA",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
