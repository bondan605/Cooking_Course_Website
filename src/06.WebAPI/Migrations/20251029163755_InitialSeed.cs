using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyApp.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActivated",
                table: "Courses",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "Indicates whether the payment method is active");

            migrationBuilder.AddColumn<bool>(
                name: "IsActivated",
                table: "Categories",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "Indicates whether the payment method is active");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/category/rendangsapi.svg", true });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/category/colddrink.svg", true });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/category/cookies.svg", true });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/category/desert.svg", true });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/category/eastern.svg", true });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/category/hotdrink.svg", true });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/category/junkfood.svg", true });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/category/western.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/sushi-salmon.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/ramen.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/rendang.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/pempek.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/soto-banjar.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/tomyum.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/takoyaki.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/jajangmeyon.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/sate.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/strawberry-float.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/chocolatecookies.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/green-tea.svg", true });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ImageUrl", "IsActivated" },
                values: new object[] { "images/course/spaghetti.svg", true });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CategoryId", "CourseName", "CoursePrice", "CreatedAt", "Description", "ImageUrl", "IsActivated", "UpdatedAt" },
                values: new object[,]
                {
                    { 14, 6, "Bandrek", 150000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Bandrek", "images/course/bandrek.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15, 4, "Blueberry Cheesecake", 150000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Blueberry Cheesecake", "images/course/blueberry-cheesecake.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16, 7, "Cheese Burger", 450000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Cheese Burger", "images/course/cheeseburger.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17, 4, "Chocolate Lava Cake", 300000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Chocolate Lava Cake", "images/course/chocolate-lava-cake.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, 6, "Es Kopi Susu Gula Aren", 140000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Es Kopi Susu Gula Aren", "images/course/es-kopi-susu-gula-aren.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19, 8, "Fish and Chips", 450000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Fish and Chips", "images/course/fish-and-chips.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, 7, "Fries", 200000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Fries", "images/course/fries.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21, 6, "Hot Chocolate Caramel", 125000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Hot Chocolate Caramel", "images/course/hot-chocolate-caramel.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 22, 5, "Lebanese Mezze", 325000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Lebanese Mezze", "images/course/lebanese-mezze.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 23, 5, "Lemonade Mint", 225000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Lemonade Mint", "images/course/lemonade-mint.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 24, 2, "Matcha Boba", 175000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Matcha Boba", "images/course/matcha-boba.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 25, 6, "Matcha Latte", 185000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Matcha Latte", "images/course/matcha-latte.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 26, 5, "Moroccan Tagine", 375000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Moroccan Tagine", "images/course/moroccan-tagine.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 27, 7, "Nuggets", 375000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Nuggets", "images/course/nuggets.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 28, 3, "Oatmeal Raisin Cookies", 225000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Oatmeal Raisin Cookies", "images/course/oatmeal-raisin-cookies.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 29, 8, "Pasta", 250000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Pasta", "images/course/pasta.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 30, 3, "Peanut Butter Cookies", 130000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Peanut Butter Cookies", "images/course/peanut-butter-cookies.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 31, 5, "Persian Kebab", 430000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Persian Kebab", "images/course/persian-kebab.png", false, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 32, 7, "Pizza", 400000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Pizza", "images/course/pizza.png", false, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 33, 5, "Shawarma Falafel", 350000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Shawarma Falafel", "images/course/shawarma-falafel.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 34, 8, "Steak", 450000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Steak", "images/course/steak.png", true, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 35, 3, "Sugar Cookies", 150000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Sugar Cookies", "images/course/sugar-cookies.png", false, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 36, 6, "Wedang Jahe", 120000m, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Master Cooked Wedang Jahe", "images/course/wedang-jahe.png", false, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "InvoiceId", "InvoiceDate", "ItemCount", "PaymentId", "TotalPaid", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Utc), 2, 1, 500000m, 2 },
                    { 2, new DateTime(2025, 10, 29, 0, 0, 0, 0, DateTimeKind.Utc), 1, 2, 300000m, 3 },
                    { 3, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Utc), 1, 3, 250000m, 4 },
                    { 4, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Utc), 1, 4, 400000m, 5 },
                    { 5, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Utc), 1, 5, 150000m, 2 }
                });

            migrationBuilder.InsertData(
                table: "MyClasses",
                columns: new[] { "MyClassId", "CourseId", "CourseScheduleId", "EnrolledAt", "UserId" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 2, 2, 2, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 3, 3, 3, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 4, 4, 4, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 5, 5, 5, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Utc), 5 }
                });

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "images/payment/gopay.svg");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "images/payment/dana.svg");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "images/payment/ovo.svg");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "images/payment/bri.svg");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "images/payment/bca.svg");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "images/payment/mandiri.svg");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "images/payment/bni.svg");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$CKD.J6znSqpCNulTu7nfqOrUO0.uGjD2UhJlFArr0UTBFxIsJ/fR2");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$qK4NPttOZkDgFirJ99MdlugoQ2vcfaZ0cv25akBV1wWks6.dP1CgS");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Email", "Password", "Username" },
                values: new object[] { "hana@example.com", "$2a$11$gC.n2abeX8VWt66yDRLWU.MEYTBP/FivZUiME2N2syCKwgvxfwgCW", "hana" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Email", "Password", "Username" },
                values: new object[] { "faisal@example.com", "$2a$11$4ytJmu0kOzG1G22coHbNNO3GaDVOv2sbC7xdO5x0tZAWFf2bn179q", "faisal" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Email", "Password", "Username" },
                values: new object[] { "bowo@example.com", "$2a$11$tnRzPgwZpFwsgneLEfdU../fIPN3Bx1prNxfYuNZQ1ZqZjL2NfY8W", "bowo" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActivated", "Password", "UpdatedAt", "UserRoleId", "Username" },
                values: new object[,]
                {
                    { 6, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), "fadhlih@example.com", true, "$2a$11$.IoprWS5wRYc3V23gzfNsey9qJ3zz5H0EE/SVWS/IZPmdhMk2fF/i", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, "fadhlih" },
                    { 7, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), "niken@example.com", true, "$2a$11$2oA/v5dXDqvtLGk1MGLuieKdxn9tXGiIQCDjezfPT/sWqvz3p7/Y.", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, "niken" }
                });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "CartId", "CategoryId", "CourseId", "InvoiceId", "IsSelected", "ScheduleId", "UserId" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, true, 1, 2 },
                    { 2, 1, 2, 1, true, 2, 2 },
                    { 3, 1, 3, 2, true, 3, 3 },
                    { 4, 1, 4, 3, true, 4, 4 },
                    { 5, 1, 5, 4, true, 5, 5 },
                    { 6, 2, 10, 5, true, 6, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                table: "Carts",
                keyColumn: "CartId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 36);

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
                table: "MyClasses",
                keyColumn: "MyClassId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MyClasses",
                keyColumn: "MyClassId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7);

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

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "IsActivated",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "IsActivated",
                table: "Categories");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1Eb4Imqd20SuyWF5ud526ohQnbbsJSxHo/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1FCKNfPOlHI12Ibn2Rn0MEgbfMzCe20-j/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1lwpcjvz4VwOjxlG1mlc_awdJj7mrjQRP/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1GkzkHmP6FN24glhDrNXLorY7q5UA0lUL/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1MrxucOtCued8k_UNiSjNm4O1NWYcqSI5/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1xy2ksG8amLJA0k6SWNlEMlCbYVlVUmNl/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1eQ9PYkC6Z_HeHRupLuW_xbkBr3IOkwmF/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1sNAWh-4neI91vBwOACNCuAxFJLfj3v2k/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1w4ZnPTzOqmYm1-kVMHon7iL3Yf_RW7sV/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1PvfdwubRwbueBVwh68_zJsbjGb4VLYKS/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1aCzTHPnuPR8YcNb0coVnQTK4FngnaUBF/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1wwvrM5w0TNN5i4GAEr4oXDUJTbCPCgtS/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1kEvX5FpBK6cLZULVUYCWLR-8JUS7JPkI/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1IjbpG9adR9JoG2Kic90ZJxEt9PdQ7tZW/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1My4Wg0JtHOzUngpRFp8uQLbFRsSr-usi/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1mS54nlJnWNyzToLTM_DM_GZZkgGI8dXX/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1afqwCLsTJDyKlbyPLKGksTgnMZCBHiSF/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1ZoWlW1rK4kg2vpuvBMjAvIYAarVB2OAj/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1DomKwutXM2NIclwMoGHCpAK2JpeigrDe/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/13-yOha_qyDS4rt3cX3zbrjpJYXretdtx/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 13,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/13-yOha_qyDS4rt3cX3zbrjpJYXretdtx/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1boXIoqztbyZ3LMOXbv-8KbLzjBZsREyd/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1xBqatHomHWROpHVCJzW8XrPCiwxM38jx/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1MMDqXdQMBljvP0dbtjd1F-o6pKioAxZk/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/15Fo9oePGBSUHYEfjoH9VgExW4kMjeRRF/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1EyWZOPBFVBHlvjhRsvRzyRHL9XK-qzj_/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1L7ltZgo4FDOq0wOM4TExsNEPjfYcr5Tw/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "https://drive.google.com/file/d/1uYZOz27zZ-Wawp41mGW4Nz0H-rHoxzsz/view?usp=sharing");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "hashed_admin_password");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "hashed_bondan_password");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Email", "Password", "Username" },
                values: new object[] { "rara@example.com", "hashed_rara_password", "rara" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Email", "Password", "Username" },
                values: new object[] { "dwi@example.com", "hashed_dwi_password", "dwi" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Email", "Password", "Username" },
                values: new object[] { "agus@example.com", "hashed_agus_password", "agus" });
        }
    }
}
