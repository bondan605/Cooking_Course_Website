using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyApp.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Category Name - Must be unique"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "Detailed Category Description"),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "URL path to Categories Image"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Timestamp when category was created"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Timestamp when category was last updated")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "PaymentMethods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActivated = table.Column<bool>(type: "bit", nullable: false, comment: "Indicates whether the payment method is active")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Course Name"),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Detailed Course Description"),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "URL path to Course Image"),
                    CoursePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Course Price in Decimal format"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Timestamp when product was created"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Timestamp when product was last updated"),
                    CategoryId = table.Column<int>(type: "int", nullable: false, comment: "Foreign key reference to Category")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_Categories",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActivated = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UserRoleId = table.Column<int>(type: "int", nullable: false, comment: "Foreign key reference to UserRole table")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_UserRoles_UserRoleId",
                        column: x => x.UserRoleId,
                        principalTable: "UserRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseSchedules",
                columns: table => new
                {
                    ScheduleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScheduleDate = table.Column<DateTime>(type: "datetime", nullable: false, comment: "Course schedule date"),
                    CourseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSchedules", x => x.ScheduleId);
                    table.ForeignKey(
                        name: "FK_CourseSchedules_Courses",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    InvoiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    TotalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Total amount paid by user"),
                    ItemCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.InvoiceId);
                    table.ForeignKey(
                        name: "FK_Invoices_PaymentMethods_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "PaymentMethods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoices_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MyClasses",
                columns: table => new
                {
                    MyClassId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    EnrolledAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MyClasses", x => x.MyClassId);
                    table.ForeignKey(
                        name: "FK_MyClasses_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MyClasses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    CartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ScheduleId = table.Column<int>(type: "int", nullable: true),
                    InvoiceId = table.Column<int>(type: "int", nullable: true),
                    IsSelected = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Indicates whether course is selected in cart")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.CartId);
                    table.ForeignKey(
                        name: "FK_Carts_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Carts_CourseSchedules_ScheduleId",
                        column: x => x.ScheduleId,
                        principalTable: "CourseSchedules",
                        principalColumn: "ScheduleId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Carts_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Carts_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "InvoiceId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Carts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "CreatedAt", "Description", "ImageUrl", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Asian", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Courses related to Asian Food", "https://drive.google.com/file/d/1Eb4Imqd20SuyWF5ud526ohQnbbsJSxHo/view?usp=sharing", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "Cold Drink", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Courses related to Cold Drink", "https://drive.google.com/file/d/1FCKNfPOlHI12Ibn2Rn0MEgbfMzCe20-j/view?usp=sharing", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, "Cookies", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Courses Related to cookies", "https://drive.google.com/file/d/1lwpcjvz4VwOjxlG1mlc_awdJj7mrjQRP/view?usp=sharing", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, "Dessert", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Courses related to Dessert", "https://drive.google.com/file/d/1GkzkHmP6FN24glhDrNXLorY7q5UA0lUL/view?usp=sharing", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, "Eastern", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Courses related to Eastern Food", "https://drive.google.com/file/d/1MrxucOtCued8k_UNiSjNm4O1NWYcqSI5/view?usp=sharing", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, "Hot Drinks", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Courses Related to Hot Drinks", "https://drive.google.com/file/d/1xy2ksG8amLJA0k6SWNlEMlCbYVlVUmNl/view?usp=sharing", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, "Junkfood", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Courses Related to Junkfood", "https://drive.google.com/file/d/1eQ9PYkC6Z_HeHRupLuW_xbkBr3IOkwmF/view?usp=sharing", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, "Western", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Courses Related to Western", "https://drive.google.com/file/d/1sNAWh-4neI91vBwOACNCuAxFJLfj3v2k/view?usp=sharing", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "PaymentMethods",
                columns: new[] { "Id", "ImageUrl", "IsActivated", "PaymentName" },
                values: new object[,]
                {
                    { 1, "https://drive.google.com/file/d/1boXIoqztbyZ3LMOXbv-8KbLzjBZsREyd/view?usp=sharing", true, "Gopay" },
                    { 2, "https://drive.google.com/file/d/1xBqatHomHWROpHVCJzW8XrPCiwxM38jx/view?usp=sharing", true, "Dana" },
                    { 3, "https://drive.google.com/file/d/1MMDqXdQMBljvP0dbtjd1F-o6pKioAxZk/view?usp=sharing", true, "OVO" },
                    { 4, "https://drive.google.com/file/d/15Fo9oePGBSUHYEfjoH9VgExW4kMjeRRF/view?usp=sharing", false, "BRI" },
                    { 5, "https://drive.google.com/file/d/1EyWZOPBFVBHlvjhRsvRzyRHL9XK-qzj_/view?usp=sharing", true, "BCA" },
                    { 6, "https://drive.google.com/file/d/1L7ltZgo4FDOq0wOM4TExsNEPjfYcr5Tw/view?usp=sharing", true, "Mandiri" },
                    { 7, "https://drive.google.com/file/d/1uYZOz27zZ-Wawp41mGW4Nz0H-rHoxzsz/view?usp=sharing", true, "BNI" }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "Role" },
                values: new object[,]
                {
                    { 1, "ADMIN" },
                    { 2, "USER" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CategoryId", "CourseName", "CoursePrice", "CreatedAt", "Description", "ImageUrl", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, "Sushi Salmon with Mentai", 200000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Learn the basics of Cooked Sushi Salmon with Mentai", "https://drive.google.com/file/d/1w4ZnPTzOqmYm1-kVMHon7iL3Yf_RW7sV/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 1, "Ichiraku Ramen", 300000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Deep dive into Cooked Ichiraku ramen.", "https://drive.google.com/file/d/1PvfdwubRwbueBVwh68_zJsbjGb4VLYKS/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, 1, "Rendang Sapi", 200000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Rendang Sapi From Padang", "https://drive.google.com/file/d/1aCzTHPnuPR8YcNb0coVnQTK4FngnaUBF/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, 1, "[Complit Package] Pempek Palembang", 600000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Pempek Palembang", "https://drive.google.com/file/d/1wwvrM5w0TNN5i4GAEr4oXDUJTbCPCgtS/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, 1, "Soto Banjar Limau Kuit", 150000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Soto Banjar Limau Kuit", "https://drive.google.com/file/d/1kEvX5FpBK6cLZULVUYCWLR-8JUS7JPkI/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 1, "Tom Yum Thailand", 450000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Tom Yum Thailand", "https://drive.google.com/file/d/1IjbpG9adR9JoG2Kic90ZJxEt9PdQ7tZW/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, 1, "Takoyaki Octopus", 150000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Takoyaki Octopus", "https://drive.google.com/file/d/1My4Wg0JtHOzUngpRFp8uQLbFRsSr-usi/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, 1, "Jajangmeyon", 250000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Jajangmeyon", "https://drive.google.com/file/d/1mS54nlJnWNyzToLTM_DM_GZZkgGI8dXX/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, 1, "Sate Padang", 300000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Sate Padang", "https://drive.google.com/file/d/1afqwCLsTJDyKlbyPLKGksTgnMZCBHiSF/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, 2, "Strawberry Float", 150000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Strawberry Float", "https://drive.google.com/file/d/1ZoWlW1rK4kg2vpuvBMjAvIYAarVB2OAj/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, 3, "Chocholate Cookies", 200000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Chocholate Cookies", "https://drive.google.com/file/d/1DomKwutXM2NIclwMoGHCpAK2JpeigrDe/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, 4, "Green Tea Cheesecake", 400000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Green Tea Cheesecake", "https://drive.google.com/file/d/13-yOha_qyDS4rt3cX3zbrjpJYXretdtx/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13, 8, "Italian Spaghetti Bolognese", 450000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Italian Spaghetti Bolognese", "https://drive.google.com/file/d/13-yOha_qyDS4rt3cX3zbrjpJYXretdtx/view?usp=sharing", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActivated", "Password", "UpdatedAt", "UserRoleId", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), "admin@example.com", true, "hashed_admin_password", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 1, "admin" },
                    { 2, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), "bondan@example.com", true, "hashed_bondan_password", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, "bondan" },
                    { 3, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), "rara@example.com", false, "hashed_rara_password", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, "rara" },
                    { 4, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), "dwi@example.com", true, "hashed_dwi_password", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, "dwi" },
                    { 5, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), "agus@example.com", true, "hashed_agus_password", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, "agus" }
                });

            migrationBuilder.InsertData(
                table: "CourseSchedules",
                columns: new[] { "ScheduleId", "CourseId", "ScheduleDate" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 2, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, 3, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, 4, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, 5, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 6, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_Carts_CategoryId",
                table: "Carts",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_CourseId",
                table: "Carts",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_InvoiceId",
                table: "Carts",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_ScheduleId",
                table: "Carts",
                column: "ScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId",
                table: "Carts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CategoryId",
                table: "Courses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_Name",
                table: "Courses",
                column: "CourseName");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_Price",
                table: "Courses",
                column: "CoursePrice");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSchedules_CourseId",
                table: "CourseSchedules",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_PaymentId",
                table: "Invoices",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_UserId",
                table: "Invoices",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MyClasses_CourseId",
                table: "MyClasses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_MyClasses_UserId",
                table: "MyClasses",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_PaymentName",
                table: "PaymentMethods",
                column: "PaymentName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserRoleId",
                table: "Users",
                column: "UserRoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "MyClasses");

            migrationBuilder.DropTable(
                name: "CourseSchedules");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "PaymentMethods");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "UserRoles");
        }
    }
}
