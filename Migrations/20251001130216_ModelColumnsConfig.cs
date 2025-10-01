using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContactManagerDAL.Migrations
{
    /// <inheritdoc />
    public partial class ModelColumnsConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PersonalData",
                table: "PersonalData");

            migrationBuilder.RenameTable(
                name: "PersonalData",
                newName: "people");

            migrationBuilder.RenameColumn(
                name: "Salary",
                table: "people",
                newName: "salary");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "people",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "people",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Married",
                table: "people",
                newName: "married");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "people",
                newName: "date_of_birth");

            migrationBuilder.AddPrimaryKey(
                name: "PK_people",
                table: "people",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_people",
                table: "people");

            migrationBuilder.RenameTable(
                name: "people",
                newName: "PersonalData");

            migrationBuilder.RenameColumn(
                name: "salary",
                table: "PersonalData",
                newName: "Salary");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "PersonalData",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "PersonalData",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "married",
                table: "PersonalData",
                newName: "Married");

            migrationBuilder.RenameColumn(
                name: "date_of_birth",
                table: "PersonalData",
                newName: "DateOfBirth");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PersonalData",
                table: "PersonalData",
                column: "Id");
        }
    }
}
