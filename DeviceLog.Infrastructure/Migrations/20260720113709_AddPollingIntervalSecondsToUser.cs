using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeviceLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPollingIntervalSecondsToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PollingIntervalSeconds",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PollingIntervalSeconds",
                table: "Users");
        }
    }
}
