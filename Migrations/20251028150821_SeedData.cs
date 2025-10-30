using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestorAlumnosApi.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cursos",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Programación I" },
                    { 2, "Matemática Aplicada" }
                });

            migrationBuilder.InsertData(
                table: "Profesores",
                columns: new[] { "Id", "Especialidad", "Nombre" },
                values: new object[,]
                {
                    { 1, "C#", "Laura Gómez" },
                    { 2, "Bases de Datos", "Carlos Díaz" }
                });

            migrationBuilder.InsertData(
                table: "CursoProfesores",
                columns: new[] { "CursoId", "ProfesorId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 2, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CursoProfesores",
                keyColumns: new[] { "CursoId", "ProfesorId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "CursoProfesores",
                keyColumns: new[] { "CursoId", "ProfesorId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "CursoProfesores",
                keyColumns: new[] { "CursoId", "ProfesorId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Profesores",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Profesores",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
