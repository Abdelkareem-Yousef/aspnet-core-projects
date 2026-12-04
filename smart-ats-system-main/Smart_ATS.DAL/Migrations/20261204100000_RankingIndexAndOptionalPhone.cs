using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smart_ATS.DAL.Migrations
{
    /// <summary>
    /// 1. Adds the ranking index (JobId, MatchScore, Status) declared in ApplicationConfigration
    ///    (NFR-PERF-04). It starts with JobId, so it replaces the plain JobId index.
    /// 2. Makes ApplicationUser.PhoneNumber nullable (phone is optional on registration).
    /// </summary>
    public partial class RankingIndexAndOptionalPhone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Applications_JobId",
                table: "Applications");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_JobId_MatchScore_Status",
                table: "Applications",
                columns: new[] { "JobId", "MatchScore", "Status" });

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "ApplicationUser",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Applications_JobId_MatchScore_Status",
                table: "Applications");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_JobId",
                table: "Applications",
                column: "JobId");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "ApplicationUser",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);
        }
    }
}
