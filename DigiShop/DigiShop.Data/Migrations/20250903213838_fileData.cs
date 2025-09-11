using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigiShop.Data.Migrations
{
    public partial class fileData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "FileData",
                table: "ProductFile",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0]);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileData",
                table: "ProductFile");
        }
    }
}
