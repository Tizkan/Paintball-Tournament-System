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
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS `__update_ck_users_role`;");
            migrationBuilder.Sql(
                "CREATE PROCEDURE `__update_ck_users_role`() " +
                "BEGIN " +
                "  IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'Users' AND CONSTRAINT_NAME = 'CK_Users_Role' AND CONSTRAINT_TYPE = 'CHECK') THEN " +
                "    ALTER TABLE `Users` DROP CHECK `CK_Users_Role`; " +
                "  END IF; " +
                "  ALTER TABLE `Users` ADD CONSTRAINT `CK_Users_Role` CHECK (`Role` IN ('Admin', 'Organizer', 'Captain', 'Referee')); " +
                "END;");
            migrationBuilder.Sql("CALL `__update_ck_users_role`();");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS `__update_ck_users_role`;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep the expanded constraint on downgrade so existing Organizer accounts remain valid.
        }
    }
}
