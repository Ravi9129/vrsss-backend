using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace vrsss.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class NameIdColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "UserSessions",
                newName: "UserSessionId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Users",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Resumes",
                newName: "ResumeId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Jobs",
                newName: "JobId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "JobMasters",
                newName: "JobMasterId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "JobApplications",
                newName: "JobApplicationId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ContactEnquiries",
                newName: "ContactEnquiryId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Cities",
                newName: "CityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserSessionId",
                table: "UserSessions",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ResumeId",
                table: "Resumes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "JobId",
                table: "Jobs",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "JobMasterId",
                table: "JobMasters",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "JobApplicationId",
                table: "JobApplications",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ContactEnquiryId",
                table: "ContactEnquiries",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CityId",
                table: "Cities",
                newName: "Id");
        }
    }
}
