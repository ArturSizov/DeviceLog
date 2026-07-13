using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeviceLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserProfileTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DevicesEntity_UsersEntity_UserId",
                table: "DevicesEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersEntity_AspNetUsers_AppUserId",
                table: "UsersEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersEntity",
                table: "UsersEntity");

            migrationBuilder.DropIndex(
                name: "IX_UsersEntity_Name",
                table: "UsersEntity");

            migrationBuilder.RenameTable(
                name: "UsersEntity",
                newName: "Users");

            migrationBuilder.RenameIndex(
                name: "IX_UsersEntity_AppUserId",
                table: "Users",
                newName: "IX_Users_AppUserId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Users",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IsDeleted",
                table: "Users",
                column: "IsDeleted");

            migrationBuilder.AddForeignKey(
                name: "FK_DevicesEntity_Users_UserId",
                table: "DevicesEntity",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_AspNetUsers_AppUserId",
                table: "Users",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DevicesEntity_Users_UserId",
                table: "DevicesEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_AspNetUsers_AppUserId",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_IsDeleted",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "UsersEntity");

            migrationBuilder.RenameIndex(
                name: "IX_Users_AppUserId",
                table: "UsersEntity",
                newName: "IX_UsersEntity_AppUserId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "UsersEntity",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "UsersEntity",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersEntity",
                table: "UsersEntity",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UsersEntity_Name",
                table: "UsersEntity",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DevicesEntity_UsersEntity_UserId",
                table: "DevicesEntity",
                column: "UserId",
                principalTable: "UsersEntity",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsersEntity_AspNetUsers_AppUserId",
                table: "UsersEntity",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
