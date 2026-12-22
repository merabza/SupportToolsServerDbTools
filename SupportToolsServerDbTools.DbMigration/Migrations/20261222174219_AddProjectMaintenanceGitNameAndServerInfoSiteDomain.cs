using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupportToolsServerDbTools.DbMigration.Migrations;

/// <inheritdoc />
public partial class _20261222174219_AddProjectMaintenanceGitNameAndServerInfoSiteDomain : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "SiteDomain",
            table: "ServerInfos",
            type: "nvarchar(253)",
            maxLength: 253,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "MaintenanceGitName",
            table: "Projects",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SiteDomain",
            table: "ServerInfos");

        migrationBuilder.DropColumn(
            name: "MaintenanceGitName",
            table: "Projects");
    }
}
