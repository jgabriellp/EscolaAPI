using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscolaAPI.Migrations
{
    /// <inheritdoc />
    public partial class ProfessorTurmaComponenteOpcional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorTurmaComponentes_ComponentesCurriculares_Component~",
                table: "ProfessorTurmaComponentes");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CriadoEm",
                table: "Usuarios",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<int>(
                name: "ComponenteCurricularId",
                table: "ProfessorTurmaComponentes",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataNascimento",
                table: "Alunos",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "SenhaHash",
                value: "$2a$11$TwB7rsYaFwACZ2XTi2wP2.fejFcVTkO7HXhSuOETgPLhbbjdbv6Te");

            migrationBuilder.AddForeignKey(
                name: "FK_ProfessorTurmaComponentes_ComponentesCurriculares_Component~",
                table: "ProfessorTurmaComponentes",
                column: "ComponenteCurricularId",
                principalTable: "ComponentesCurriculares",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorTurmaComponentes_ComponentesCurriculares_Component~",
                table: "ProfessorTurmaComponentes");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CriadoEm",
                table: "Usuarios",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<int>(
                name: "ComponenteCurricularId",
                table: "ProfessorTurmaComponentes",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataNascimento",
                table: "Alunos",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "SenhaHash",
                value: "$2a$11$SypEH.21Afz68wRUxvR8gOb1AtoTMQzvQF2J50Vn/SFIXnMRIgxm6");

            migrationBuilder.AddForeignKey(
                name: "FK_ProfessorTurmaComponentes_ComponentesCurriculares_Component~",
                table: "ProfessorTurmaComponentes",
                column: "ComponenteCurricularId",
                principalTable: "ComponentesCurriculares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
