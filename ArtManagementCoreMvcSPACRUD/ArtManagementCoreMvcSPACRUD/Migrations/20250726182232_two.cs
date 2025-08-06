using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtManagementCoreMvcSPACRUD.Migrations
{
    /// <inheritdoc />
    public partial class two : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsPaid",
                table: "Sales",
                newName: "Ispaid");

            migrationBuilder.UpdateData(
                table: "CustomerTypes",
                keyColumn: "CustomerTypeId",
                keyValue: 2,
                column: "CustomerTypeName",
                value: "Vip");

            migrationBuilder.UpdateData(
                table: "CustomerTypes",
                keyColumn: "CustomerTypeId",
                keyValue: 3,
                column: "CustomerTypeName",
                value: "EXclusive");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Ispaid",
                table: "Sales",
                newName: "IsPaid");

            migrationBuilder.UpdateData(
                table: "CustomerTypes",
                keyColumn: "CustomerTypeId",
                keyValue: 2,
                column: "CustomerTypeName",
                value: "Exclusive");

            migrationBuilder.UpdateData(
                table: "CustomerTypes",
                keyColumn: "CustomerTypeId",
                keyValue: 3,
                column: "CustomerTypeName",
                value: "Premium");
        }
    }
}
