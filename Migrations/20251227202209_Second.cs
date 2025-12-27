using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerX_dotnet.Migrations
{
    /// <inheritdoc />
    public partial class Second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentProfiles",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreferredLanguage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentEducationLevel = table.Column<int>(type: "int", nullable: false),
                    BoardOrUniversity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolOrCollegeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stream = table.Column<int>(type: "int", nullable: true),
                    CurrentYearOrSemester = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OverallPercentageOrCGPA = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HasTakenGapYear = table.Column<bool>(type: "bit", nullable: false),
                    NumberOfGapYears = table.Column<int>(type: "int", nullable: true),
                    ReasonForGap = table.Column<int>(type: "int", nullable: true),
                    AreasOfInterest = table.Column<int>(type: "int", nullable: true),
                    PreferredCareerDomain = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DreamJobOrRole = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TechnicalSkills = table.Column<int>(type: "int", nullable: true),
                    SoftSkills = table.Column<int>(type: "int", nullable: true),
                    SkillLevel = table.Column<int>(type: "int", nullable: true),
                    Hobbies = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExtracurricularActivities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcademicAchievements = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Scholarships = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RankOrMeritCertificates = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompetitionsOrHackathons = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SportsOrCulturalAchievements = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Certifications = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CertificationCourseName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CertificationPlatform = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CertificationYear = table.Column<int>(type: "int", nullable: true),
                    AppearedForCompetitiveExams = table.Column<bool>(type: "bit", nullable: false),
                    ExamName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExamScoreOrRank = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExamYear = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentProfiles", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_StudentProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentProfiles_UserId",
                table: "StudentProfiles",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentProfiles");
        }
    }
}
