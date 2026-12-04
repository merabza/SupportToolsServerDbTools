using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupportToolsServerDbTools.DbMigration.Migrations;

/// <inheritdoc />
public partial class _20261203191133_AddServerInfoHtmlDeployFolder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "HtmlDeployFolder",
            table: "ServerInfos",
            type: "nvarchar(260)",
            maxLength: 260,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "HtmlDeployFolder",
            table: "ServerInfos");
    }
}
