using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayrollSystem.Logic.Contexts.Migrations.Sqlite
{
    /// <inheritdoc />
    public partial class InitialSqlite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    PositionID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false, collation: "NOCASE"),
                    RatePerHour = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.PositionID);
                });

            migrationBuilder.CreateTable(
                name: "SalaryAdjustments",
                columns: table => new
                {
                    SalaryAdjustmentID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false, collation: "BINARY"),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryAdjustments", x => x.SalaryAdjustmentID);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                    Gender = table.Column<char>(type: "TEXT", unicode: false, fixedLength: true, maxLength: 1, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EmploymentStartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EmploymentEndDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PositionID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeID);
                    table.ForeignKey(
                        name: "FK_Employees_Positions",
                        column: x => x.PositionID,
                        principalTable: "Positions",
                        principalColumn: "PositionID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PayrollEntries",
                columns: table => new
                {
                    PayrollEntryID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HoursWorked = table.Column<float>(type: "REAL", nullable: false),
                    HoursOvertime = table.Column<float>(type: "REAL", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EmployeeID = table.Column<int>(type: "INTEGER", nullable: false),
                    CurrentPositionID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayrollEntries", x => x.PayrollEntryID);
                    table.ForeignKey(
                        name: "FK_PayrollEntries_Employees",
                        column: x => x.EmployeeID,
                        principalTable: "Employees",
                        principalColumn: "EmployeeID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PayrollEntries_Positions",
                        column: x => x.CurrentPositionID,
                        principalTable: "Positions",
                        principalColumn: "PositionID");
                });

            migrationBuilder.CreateTable(
                name: "SalaryAdjustmentDetails",
                columns: table => new
                {
                    SalaryAdjustmentDetailID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ratio = table.Column<float>(type: "REAL", nullable: false),
                    Value = table.Column<decimal>(type: "TEXT", nullable: false),
                    SalaryAdjustmentID = table.Column<int>(type: "INTEGER", nullable: false),
                    PayrollEntryID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryAdjustmentDetails", x => x.SalaryAdjustmentDetailID);
                    table.ForeignKey(
                        name: "FK_SalaryAdjustmentDetails_PayrollEntries",
                        column: x => x.PayrollEntryID,
                        principalTable: "PayrollEntries",
                        principalColumn: "PayrollEntryID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SalaryAdjustmentDetails_SalaryAdjustments",
                        column: x => x.SalaryAdjustmentID,
                        principalTable: "SalaryAdjustments",
                        principalColumn: "SalaryAdjustmentID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_PositionID",
                table: "Employees",
                column: "PositionID");

            migrationBuilder.CreateIndex(
                name: "IX_PayrollEntries_CurrentPositionID",
                table: "PayrollEntries",
                column: "CurrentPositionID");

            migrationBuilder.CreateIndex(
                name: "IX_PayrollEntries_EmployeeID",
                table: "PayrollEntries",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Positions",
                table: "Positions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalaryAdjustmentDetails",
                table: "SalaryAdjustmentDetails",
                columns: new[] { "PayrollEntryID", "SalaryAdjustmentID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalaryAdjustmentDetails_SalaryAdjustmentID",
                table: "SalaryAdjustmentDetails",
                column: "SalaryAdjustmentID");

            migrationBuilder.CreateIndex(
                name: "IX_SalaryAdjustments",
                table: "SalaryAdjustments",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalaryAdjustmentDetails");

            migrationBuilder.DropTable(
                name: "PayrollEntries");

            migrationBuilder.DropTable(
                name: "SalaryAdjustments");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Positions");
        }
    }
}
