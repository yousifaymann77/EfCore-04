using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EfCore_04Assign.Migrations
{
    /// <inheritdoc />
    public partial class SeedBranchAndManager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "Stanley, Alexandria", "Alexandria Branch", "0334567890" },
                    { "MNF-01", "Paris street , ShebinElkom", "Menofia Main Branch", "0223456789" }
                });

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "BranchCode", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "MNF-01", "Yousef@bank.com", "Yousif Ayman", new DateTime(2020, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01012345678" },
                    { 2, "ALX-01", "mohamed@bank.com", "Mohamed Ahmed", new DateTime(2021, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "01098765432" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "ALX-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "MNF-01");
        }
    }
}
