using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Paintball.Web.Data;

#nullable disable

namespace Paintball.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261130130000_AllowPendingApprovalStatus")]
public partial class AllowPendingApprovalStatus : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("ALTER TABLE `matchresults` DROP CHECK `CK_MatchResults_Status`;");
        migrationBuilder.Sql("ALTER TABLE `matchresults` ADD CONSTRAINT `CK_MatchResults_Status` CHECK (`Status` IN ('Draft', 'PendingApproval', 'Final'));");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("ALTER TABLE `matchresults` DROP CHECK `CK_MatchResults_Status`;");
        migrationBuilder.Sql("ALTER TABLE `matchresults` ADD CONSTRAINT `CK_MatchResults_Status` CHECK (`Status` IN ('Draft', 'Final'));");
    }
}
