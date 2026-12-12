using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BL_DBSlide.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Grades",
                columns: table => new
                {
                    Grade = table.Column<string>(type: "nchar(2)", fixedLength: true, maxLength: 2, nullable: false),
                    Lower_bound = table.Column<int>(type: "int", nullable: false),
                    Upper_bound = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grades", x => x.Grade);
                });

            migrationBuilder.CreateTable(
                name: "Sections",
                columns: table => new
                {
                    Section_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Section_Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Delegate_Id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_section", x => x.Section_Id);
                });

            migrationBuilder.CreateTable(
                name: "Professors",
                columns: table => new
                {
                    Professor_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Professor_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Professor_surname = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Professor_office = table.Column<int>(type: "int", nullable: false),
                    Professor_email = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Professor_hire_date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Professor_wage = table.Column<int>(type: "int", nullable: false),
                    Section_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_professor", x => x.Professor_id);
                    table.ForeignKey(
                        name: "FK_professor_section",
                        column: x => x.Section_Id,
                        principalTable: "Sections",
                        principalColumn: "Section_Id");
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Student_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    First_Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Last_Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Birth_Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Login = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Year_Result = table.Column<int>(type: "int", nullable: false),
                    Course_Id = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    Section_Id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student", x => x.Student_Id);
                    table.ForeignKey(
                        name: "FK_student_section",
                        column: x => x.Section_Id,
                        principalTable: "Sections",
                        principalColumn: "Section_Id");
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Course_id = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Course_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Course_ects = table.Column<decimal>(type: "decimal(3,1)", nullable: false),
                    Professor_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_course", x => x.Course_id);
                    table.ForeignKey(
                        name: "FK_course_professor",
                        column: x => x.Professor_Id,
                        principalTable: "Professors",
                        principalColumn: "Professor_id");
                });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "Grade", "Lower_bound", "Upper_bound" },
                values: new object[,]
                {
                    { "B", 14, 15 },
                    { "E", 18, 20 },
                    { "F", 10, 11 },
                    { "I", 8, 9 },
                    { "IG", 0, 7 },
                    { "S", 12, 13 },
                    { "TB", 16, 17 }
                });

            migrationBuilder.InsertData(
                table: "Sections",
                columns: new[] { "Section_Id", "Delegate_Id", "Section_Name" },
                values: new object[,]
                {
                    { 1010, 12, "BSc Management" },
                    { 1020, 9, "MSc Management" },
                    { 1110, 15, "BSc Economics" },
                    { 1120, 6, "MSc Economics" },
                    { 1310, 23, "BA Sociology" },
                    { 1320, 6, "MA Sociology" }
                });

            migrationBuilder.InsertData(
                table: "Professors",
                columns: new[] { "Professor_id", "Professor_email", "Professor_hire_date", "Professor_name", "Professor_office", "Professor_surname", "Professor_wage", "Section_Id" },
                values: new object[,]
                {
                    { 1, "pzidda", new DateTime(2004, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "zidda", 402, "pietro", 1900, 1020 },
                    { 2, "adecrop", new DateTime(2003, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "decrop", 403, "alain", 1950, 1120 },
                    { 3, "pgiot", new DateTime(2002, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "giot", 404, "pierre", 2100, 1310 },
                    { 4, "clecourt", new DateTime(2003, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "lecourt", 406, "christelle", 1750, 1310 },
                    { 5, "gscheppens", new DateTime(1986, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "scheppens", 410, "georges", 2450, 1020 },
                    { 6, "flouveaux", new DateTime(1990, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "louveaux", 407, "francois", 2200, 1110 }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Student_Id", "Birth_Date", "Course_Id", "First_Name", "Last_Name", "Login", "Section_Id", "Year_Result" },
                values: new object[,]
                {
                    { 1, new DateTime(1944, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2210", "Georges", "Lucas", "glucas", 1320, 10 },
                    { 2, new DateTime(1930, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2210", "Clint", "Eastwood", "ceastwoo", 1010, 4 },
                    { 3, new DateTime(1930, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2110", "Sean", "Connery", "sconnery", 1020, 12 },
                    { 4, new DateTime(1943, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2210", "Robert", "De Niro", "rde niro", 1110, 3 },
                    { 5, new DateTime(1958, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "0", "Kevin", "Bacon", "kbacon", 1120, 16 },
                    { 6, new DateTime(1953, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "0", "Kim", "Basinger", "kbasinge", 1310, 19 },
                    { 7, new DateTime(1963, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2210", "Johnny", "Depp", "jdepp", 1110, 11 },
                    { 8, new DateTime(1967, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "0", "Julia", "Roberts", "jroberts", 1120, 17 },
                    { 9, new DateTime(1981, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2210", "Natalie", "Portman", "nportman", 1010, 4 },
                    { 10, new DateTime(1961, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2110", "Georges", "Clooney", "gclooney", 1020, 4 },
                    { 11, new DateTime(1956, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "0", "Andy", "Garcia", "agarcia", 1110, 19 },
                    { 12, new DateTime(1955, 3, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2210", "Bruce", "Willis", "bwillis", 1010, 6 },
                    { 13, new DateTime(1962, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2110", "Tom", "Cruise", "tcruise", 1020, 4 },
                    { 14, new DateTime(1976, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG1020", "Reese", "Witherspoon", "rwithers", 1020, 7 },
                    { 15, new DateTime(1966, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "0", "Sophie", "Marceau", "smarceau", 1110, 6 },
                    { 16, new DateTime(1977, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2110", "Sarah", "Michelle Gellar", "smichell", 1020, 7 },
                    { 17, new DateTime(1972, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "0", "Alyssa", "Milano", "amilano", 1110, 7 },
                    { 18, new DateTime(1972, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "0", "Jennifer", "Garner", "jgarner", 1120, 18 },
                    { 19, new DateTime(1969, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "0", "Michael J.", "Fox", "mfox", 1310, 3 },
                    { 20, new DateTime(1956, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2110", "Tom", "Hanks", "thanks", 1020, 8 },
                    { 21, new DateTime(1953, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "0", "David", "Morse", "dmorse", 1110, 2 },
                    { 22, new DateTime(1964, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG1020", "Sandra", "Bullock", "sbullock", 1010, 2 },
                    { 23, new DateTime(1964, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2210", "Keanu", "Reeves", "kreeves", 1020, 10 },
                    { 24, new DateTime(1971, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2120", "Shannen", "Doherty", "sdoherty", 1320, 2 },
                    { 25, new DateTime(1966, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "EG2210", "Halle", "Berry", "hberry", 1320, 18 }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Course_id", "Course_ects", "Course_name", "Professor_Id" },
                values: new object[,]
                {
                    { "EG1010", 3.0m, "Derivatives", 3 },
                    { "EG1020", 3.5m, "Marketing management", 2 },
                    { "EG2110", 4.0m, "Marketing engineering", 1 },
                    { "EG2120", 4.0m, "Financial Management", 3 },
                    { "EG2210", 2.5m, "Supply chain management et e-business", 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_Professor_Id",
                table: "Courses",
                column: "Professor_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Professors_Section_Id",
                table: "Professors",
                column: "Section_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Students_Section_Id",
                table: "Students",
                column: "Section_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Grades");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Professors");

            migrationBuilder.DropTable(
                name: "Sections");
        }
    }
}
