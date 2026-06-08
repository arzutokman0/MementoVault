using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MementoVault.Migrations
{
    /// <inheritdoc />
    public partial class AddNewFieldsForDesign : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemoryItems_EmotionTags_EmotionTagId",
                table: "MemoryItems");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "MemoryItems",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "EmotionTagId",
                table: "MemoryItems",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "MemoryItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Song",
                table: "MemoryItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "Time",
                table: "MemoryItems",
                type: "time",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MemoryItems_EmotionTags_EmotionTagId",
                table: "MemoryItems",
                column: "EmotionTagId",
                principalTable: "EmotionTags",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemoryItems_EmotionTags_EmotionTagId",
                table: "MemoryItems");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "MemoryItems");

            migrationBuilder.DropColumn(
                name: "Song",
                table: "MemoryItems");

            migrationBuilder.DropColumn(
                name: "Time",
                table: "MemoryItems");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "MemoryItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EmotionTagId",
                table: "MemoryItems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MemoryItems_EmotionTags_EmotionTagId",
                table: "MemoryItems",
                column: "EmotionTagId",
                principalTable: "EmotionTags",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
