using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyApp.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduleIdToMyClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<int>(
                name: "CourseScheduleId",
                table: "MyClasses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MyClasses_CourseScheduleId",
                table: "MyClasses",
                column: "CourseScheduleId");

            migrationBuilder.AddForeignKey(
                name: "FK_MyClasses_CourseSchedules_CourseScheduleId",
                table: "MyClasses",
                column: "CourseScheduleId",
                principalTable: "CourseSchedules",
                principalColumn: "ScheduleId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MyClasses_CourseSchedules_CourseScheduleId",
                table: "MyClasses");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropIndex(
                name: "IX_MyClasses_CourseScheduleId",
                table: "MyClasses");

            migrationBuilder.DropColumn(
                name: "CourseScheduleId",
                table: "MyClasses");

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
