using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyRunshaw.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261218120549_AddNotificationDeviceFid : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Fid",
            table: "NotificationDevices",
            type: "character varying(256)",
            maxLength: 256,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_NotificationDevices_Fid",
            table: "NotificationDevices",
            column: "Fid",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_NotificationDevices_Fid",
            table: "NotificationDevices");

        migrationBuilder.DropColumn(
            name: "Fid",
            table: "NotificationDevices");
    }
}
