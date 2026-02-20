using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagementWiev.Migrations
{
    /// <inheritdoc />
    public partial class newupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SubjectId",
                table: "Subjects",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "SutudentId",
                table: "Students",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "GradeId",
                table: "StudentGrades",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Subjects",
                newName: "SubjectId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Students",
                newName: "SutudentId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "StudentGrades",
                newName: "GradeId");
        }
    }
}
