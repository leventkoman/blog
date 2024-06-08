using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Blog.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class seedData3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("6318940d-bce6-4d23-8878-2b641b36caa8"));

            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("b9f108ed-15ff-40bc-b3ed-4978f4008963"));

            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("cdbbea80-9039-40cb-a988-4ffbe414105d"));

            migrationBuilder.UpdateData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("a0e6c0e7-a2e9-4bbe-ad50-bbb9e5b0e90a"),
                column: "CreatedAt",
                value: new DateTime(2024, 5, 29, 19, 22, 22, 318, DateTimeKind.Utc).AddTicks(5280));

            migrationBuilder.InsertData(
                table: "Abouts",
                columns: new[] { "Id", "CreatedAt", "Description", "ImageUrl", "IsDeleted", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("5893c499-b4c5-4c2c-b8e6-6923069ec817"), new DateTime(2024, 5, 29, 19, 22, 22, 318, DateTimeKind.Utc).AddTicks(5300), "desctiption for title4", "localhost:4200/3", false, "Deneme4", null },
                    { new Guid("5a289daf-80d4-4528-99ab-8e4618a40fd4"), new DateTime(2024, 5, 29, 19, 22, 22, 318, DateTimeKind.Utc).AddTicks(5300), "desctiption for title4", "localhost:4200/3", false, "Deneme4", null },
                    { new Guid("8b140ec4-2c73-46aa-895f-79eb13e567df"), new DateTime(2024, 5, 29, 19, 22, 22, 318, DateTimeKind.Utc).AddTicks(5290), "desctiption for title3", "localhost:4200/3", false, "Deneme3", null },
                    { new Guid("de337919-6ff2-488e-b5ae-b0cd53155b61"), new DateTime(2024, 5, 29, 19, 22, 22, 318, DateTimeKind.Utc).AddTicks(5290), "desctiption for title2", "localhost:4200/2", false, "Deneme2", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("5893c499-b4c5-4c2c-b8e6-6923069ec817"));

            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("5a289daf-80d4-4528-99ab-8e4618a40fd4"));

            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("8b140ec4-2c73-46aa-895f-79eb13e567df"));

            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("de337919-6ff2-488e-b5ae-b0cd53155b61"));

            migrationBuilder.UpdateData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("a0e6c0e7-a2e9-4bbe-ad50-bbb9e5b0e90a"),
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.InsertData(
                table: "Abouts",
                columns: new[] { "Id", "CreatedAt", "Description", "ImageUrl", "IsDeleted", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6318940d-bce6-4d23-8878-2b641b36caa8"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "desctiption for title2", "localhost:4200/2", false, "Deneme2", null },
                    { new Guid("b9f108ed-15ff-40bc-b3ed-4978f4008963"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "desctiption for title4", "localhost:4200/3", false, "Deneme4", null },
                    { new Guid("cdbbea80-9039-40cb-a988-4ffbe414105d"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "desctiption for title3", "localhost:4200/3", false, "Deneme3", null }
                });
        }
    }
}
