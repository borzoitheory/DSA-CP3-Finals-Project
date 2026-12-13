using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BanaagClinicManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentEhrFormAndSoftDeleteColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AlcoholFrequency",
                table: "StudentEHRs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Allergies",
                table: "StudentEHRs",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrentMedications",
                table: "StudentEHRs",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateLogged",
                table: "StudentEHRs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateRemoved",
                table: "StudentEHRs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DrinksAlcohol",
                table: "StudentEHRs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IrregularFrequency",
                table: "StudentEHRs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastDoctorExamDate",
                table: "StudentEHRs",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LiveChildrenCount",
                table: "StudentEHRs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MenstrualStartAge",
                table: "StudentEHRs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MiddleName",
                table: "StudentEHRs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PeriodDurationDays",
                table: "StudentEHRs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PeriodsRegular",
                table: "StudentEHRs",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhysicianName",
                table: "StudentEHRs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PregnanciesCount",
                table: "StudentEHRs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryPhysicianContact",
                table: "StudentEHRs",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrimaryPhysicianName",
                table: "StudentEHRs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "SmokesCigarettes",
                table: "StudentEHRs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SticksPerDay",
                table: "StudentEHRs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YearsSmoked",
                table: "StudentEHRs",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlcoholFrequency",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "Allergies",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "CurrentMedications",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "DateLogged",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "DateRemoved",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "DrinksAlcohol",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "IrregularFrequency",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "LastDoctorExamDate",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "LiveChildrenCount",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "MenstrualStartAge",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "MiddleName",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "PeriodDurationDays",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "PeriodsRegular",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "PhysicianName",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "PregnanciesCount",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "PrimaryPhysicianContact",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "PrimaryPhysicianName",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "SmokesCigarettes",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "SticksPerDay",
                table: "StudentEHRs");

            migrationBuilder.DropColumn(
                name: "YearsSmoked",
                table: "StudentEHRs");
        }
    }
}
