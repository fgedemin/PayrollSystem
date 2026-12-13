using Microsoft.EntityFrameworkCore;
using PayrollSystem.Logic.Configuration;

namespace PayrollSystem.Logic.Contexts.Providers;

public sealed class SqlitePayrollDbContext(DbContextOptions<SqlitePayrollDbContext> options) : PayrollDBContext(options, PayrollDatabaseProvider.SQLite)
{
    protected override string SalaryAdjustmentCodeCollation => "BINARY";
    protected override string PositionNameCollation => "NOCASE";
}