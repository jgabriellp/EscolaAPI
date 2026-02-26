using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EscolaAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSerieEComponentesCRUD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ComponentesCurriculares",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ComponentesCurriculares",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ComponentesCurriculares",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ComponentesCurriculares",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ComponentesCurriculares",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ComponentesCurriculares",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ComponentesCurriculares",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ComponentesCurriculares",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ComponentesCurriculares",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Series",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Series",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "SenhaHash",
                value: "$2a$11$THk5Su/LiZojzeRaoQuy3.JFoLzPMsHXOyGaVOe16sgKq/c1ETupa");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Series",
                columns: new[] { "Id", "Nome", "TipoAvaliacao" },
                values: new object[,]
                {
                    { 1, "3º Ano", 0 },
                    { 2, "Maternal", 1 }
                });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "SenhaHash",
                value: "$2a$11$vTk/gue35MLSXoDvEVhrcuinMRfW.xy8AC2I67lvUP0TQcR0aV/kK");

            migrationBuilder.InsertData(
                table: "ComponentesCurriculares",
                columns: new[] { "Id", "Area", "Nome", "SerieId" },
                values: new object[,]
                {
                    { 1, 0, "Português", 1 },
                    { 2, 0, "Artes", 1 },
                    { 3, 0, "Educação Física", 1 },
                    { 4, 1, "Matemática", 1 },
                    { 5, 2, "História", 1 },
                    { 6, 2, "Geografia", 1 },
                    { 7, 3, "Ciências", 1 },
                    { 8, 4, "Religião", 1 },
                    { 9, 5, "Redação", 1 }
                });
        }
    }
}
