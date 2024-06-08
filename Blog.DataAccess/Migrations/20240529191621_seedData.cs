using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Blog.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class seedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Abouts",
                columns: new[] { "Id", "CreatedAt", "Description", "ImageUrl", "IsDeleted", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6318940d-bce6-4d23-8878-2b641b36caa8"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "desctiption for title2", "localhost:4200/2", false, "Deneme2", null },
                    { new Guid("a0e6c0e7-a2e9-4bbe-ad50-bbb9e5b0e90a"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "desctiption for title1", "localhost:4200/1", false, "Deneme1", null },
                    { new Guid("b9f108ed-15ff-40bc-b3ed-4978f4008963"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "desctiption for title4", "localhost:4200/3", false, "Deneme4", null },
                    { new Guid("cdbbea80-9039-40cb-a988-4ffbe414105d"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "desctiption for title3", "localhost:4200/3", false, "Deneme3", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("6318940d-bce6-4d23-8878-2b641b36caa8"));

            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("a0e6c0e7-a2e9-4bbe-ad50-bbb9e5b0e90a"));

            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("b9f108ed-15ff-40bc-b3ed-4978f4008963"));

            migrationBuilder.DeleteData(
                table: "Abouts",
                keyColumn: "Id",
                keyValue: new Guid("cdbbea80-9039-40cb-a988-4ffbe414105d"));
        }
    }
}
