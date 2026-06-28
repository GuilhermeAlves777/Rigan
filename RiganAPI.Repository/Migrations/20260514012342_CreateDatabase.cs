using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiganAPI.Repository.Migrations
{
    /// <inheritdoc />
    public partial class CreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EMPRESA",
                table: "USUARIO",
                newName: "EMAIL");

            migrationBuilder.AddColumn<int>(
                name: "CargoId",
                table: "USUARIO",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "USUARIO",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsSystemAdmin",
                table: "USUARIO",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "EMPRESA",
                columns: table => new
                {
                    ID_EMPRESA = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NOME = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMPRESA", x => x.ID_EMPRESA);
                });

            migrationBuilder.CreateIndex(
                name: "IX_USUARIO_EmpresaId",
                table: "USUARIO",
                column: "EmpresaId");

            migrationBuilder.AddForeignKey(
                name: "FK_USUARIO_EMPRESA_EmpresaId",
                table: "USUARIO",
                column: "EmpresaId",
                principalTable: "EMPRESA",
                principalColumn: "ID_EMPRESA",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_USUARIO_EMPRESA_EmpresaId",
                table: "USUARIO");

            migrationBuilder.DropTable(
                name: "EMPRESA");

            migrationBuilder.DropIndex(
                name: "IX_USUARIO_EmpresaId",
                table: "USUARIO");

            migrationBuilder.DropColumn(
                name: "CargoId",
                table: "USUARIO");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "USUARIO");

            migrationBuilder.DropColumn(
                name: "IsSystemAdmin",
                table: "USUARIO");

            migrationBuilder.RenameColumn(
                name: "EMAIL",
                table: "USUARIO",
                newName: "EMPRESA");
        }
    }
}
