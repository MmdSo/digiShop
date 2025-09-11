using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigiShop.Data.Migrations
{
    public partial class ReviewsUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateAt",
                table: "reviews",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "ParentId",
                table: "reviews",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_reviews_ParentId",
                table: "reviews",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_reviews_reviews_ParentId",
                table: "reviews",
                column: "ParentId",
                principalTable: "reviews",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_reviews_reviews_ParentId",
                table: "reviews");

            migrationBuilder.DropIndex(
                name: "IX_reviews_ParentId",
                table: "reviews");

            migrationBuilder.DropColumn(
                name: "CreateAt",
                table: "reviews");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "reviews");
        }
    }
}
