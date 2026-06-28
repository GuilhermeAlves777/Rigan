using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiganAPI.Repository.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoDatabaseWCargo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CargoId",
                table: "USUARIO",
                newName: "CARGO");

            migrationBuilder.CreateTable(
                name: "MAQUINA",
                columns: table => new
                {
                    ID_MAQUINA = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: true),
                    CODIGO_DA_MAQUINA = table.Column<string>(type: "TEXT", nullable: true),
                    EmpresaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MAQUINA", x => x.ID_MAQUINA);
                    table.ForeignKey(
                        name: "FK_MAQUINA_EMPRESA_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "EMPRESA",
                        principalColumn: "ID_EMPRESA",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MAQUINA_EmpresaId",
                table: "MAQUINA",
                column: "EmpresaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MAQUINA");

            migrationBuilder.RenameColumn(
                name: "CARGO",
                table: "USUARIO",
                newName: "CargoId");
        }
    }
}
