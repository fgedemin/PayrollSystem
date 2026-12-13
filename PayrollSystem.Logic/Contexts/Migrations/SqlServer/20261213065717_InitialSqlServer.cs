using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayrollSystem.Logic.Contexts.Migrations.SqlServer
{
    /// <inheritdoc />
    public partial class InitialSqlServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    PositionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RatePerHour = table.Column<decimal>(type: "decimal(14,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.PositionID);
                });

            migrationBuilder.CreateTable(
                name: "SalaryAdjustments",
                columns: table => new
                {
                    SalaryAdjustmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false, collation: "SQL_Latin1_General_CP1_CS_AS"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryAdjustments", x => x.SalaryAdjustmentID);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Gender = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "date", nullable: false),
                    EmploymentStartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EmploymentEndDate = table.Column<DateTime>(type: "date", nullable: true),
                    PositionID = table.Column<int>(type: "int", nullable: true)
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
                    PayrollEntryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoursWorked = table.Column<double>(type: "float", nullable: false),
                    HoursOvertime = table.Column<double>(type: "float", nullable: false),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false),
                    EmployeeID = table.Column<int>(type: "int", nullable: false),
                    CurrentPositionID = table.Column<int>(type: "int", nullable: false)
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
                    SalaryAdjustmentDetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ratio = table.Column<double>(type: "float", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(14,4)", nullable: false),
                    SalaryAdjustmentID = table.Column<int>(type: "int", nullable: false),
                    PayrollEntryID = table.Column<int>(type: "int", nullable: false)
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
