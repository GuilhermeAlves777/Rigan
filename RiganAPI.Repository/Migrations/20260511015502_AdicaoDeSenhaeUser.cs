using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiganAPI.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AdicaoDeSenhaeUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SENHA",
                table: "USUARIO",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "USER",
                table: "USUARIO",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SENHA",
                table: "USUARIO");

            migrationBuilder.DropColumn(
                name: "USER",
                table: "USUARIO");
        }
    }
}
