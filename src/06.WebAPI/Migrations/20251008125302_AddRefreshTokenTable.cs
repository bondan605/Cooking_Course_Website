using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyApp.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddRefreshTokenTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Carts",
                keyColumn: "CartId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Carts",
                keyColumn: "CartId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Carts",
                keyColumn: "CartId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Carts",
                keyColumn: "CartId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Carts",
                keyColumn: "CartId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MyClasses",
                keyColumn: "MyClassId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MyClasses",
                keyColumn: "MyClassId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MyClasses",
                keyColumn: "MyClassId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 3);

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "InvoiceId", "InvoiceDate", "ItemCount", "PaymentId", "TotalPaid", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 1, 2, 1200000m, 2 },
                    { 2, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, 5, 900000m, 3 },
                    { 3, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 1, 3, 450000m, 4 }
                });

            migrationBuilder.InsertData(
                table: "MyClasses",
                columns: new[] { "MyClassId", "CourseId", "EnrolledAt", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 2, 5, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 3, 7, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 4 }
                });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "CartId", "CategoryId", "CourseId", "InvoiceId", "IsSelected", "ScheduleId", "UserId" },
                values: new object[] { 1, 1, 1, 1, true, 1, 2 });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "CartId", "CategoryId", "CourseId", "InvoiceId", "ScheduleId", "UserId" },
                values: new object[] { 2, 2, 2, 1, 2, 2 });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "CartId", "CategoryId", "CourseId", "InvoiceId", "IsSelected", "ScheduleId", "UserId" },
                values: new object[,]
                {
                    { 3, 1, 5, 2, true, 4, 3 },
                    { 4, 1, 6, 2, true, 5, 3 },
                    { 5, 1, 7, 3, true, 6, 4 }
                });
        }
    }
}
