using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Roles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_RolesIdRole",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_RolesIdRole",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "RolesIdRole",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_FkIdRole",
                table: "Users",
                column: "FkIdRole");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_FkIdRole",
                table: "Users",
                column: "FkIdRole",
                principalTable: "Roles",
                principalColumn: "IdRole",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_FkIdRole",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_FkIdRole",
                table: "Users");

            migrationBuilder.AddColumn<Guid>(
                name: "RolesIdRole",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RolesIdRole",
                table: "Users",
                column: "RolesIdRole");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_RolesIdRole",
                table: "Users",
                column: "RolesIdRole",
                principalTable: "Roles",
                principalColumn: "IdRole");
        }
    }
}
