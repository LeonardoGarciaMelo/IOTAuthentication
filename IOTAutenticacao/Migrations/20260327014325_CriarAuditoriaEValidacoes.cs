using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IOTAutenticacao.Migrations
{
    /// <inheritdoc />
    public partial class CriarAuditoriaEValidacoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Uid",
                table: "TB_CARTOES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)");

            migrationBuilder.AlterColumn<string>(
                name: "NomeDono",
                table: "TB_CARTOES",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)");

            migrationBuilder.CreateTable(
                name: "TB_HISTORICO_ACESSOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    UidCartao = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    NomeUsuario = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    DataAcesso = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    StatusOperacao = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    DispositivoId = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_HISTORICO_ACESSOS", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_HISTORICO_ACESSOS");

            migrationBuilder.AlterColumn<string>(
                name: "Uid",
                table: "TB_CARTOES",
                type: "NVARCHAR2(2000)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "NomeDono",
                table: "TB_CARTOES",
                type: "NVARCHAR2(2000)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);
        }
    }
}
