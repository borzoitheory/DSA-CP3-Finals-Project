using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BanaagClinicManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddEmergencyPlanAuditAndPhoneColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateLogged",
                table: "EmergencyPlans",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateRemove",
                table: "EmergencyPlans",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "EmergencyPlans",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateLogged",
                table: "EmergencyPlans");

            migrationBuilder.DropColumn(
                name: "DateRemove",
                table: "EmergencyPlans");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "EmergencyPlans");
        }
    }
}
