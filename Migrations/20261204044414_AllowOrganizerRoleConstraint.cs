using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Paintball.Migrations
{
    /// <inheritdoc />
    public partial class AllowOrganizerRoleConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE `Users` DROP CHECK `CK_Users_Role`, ADD CONSTRAINT `CK_Users_Role` CHECK (`Role` IN ('Admin', 'Organizer', 'Captain', 'Referee'));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep the expanded constraint on downgrade so existing Organizer accounts remain valid.
        }
    }
}
