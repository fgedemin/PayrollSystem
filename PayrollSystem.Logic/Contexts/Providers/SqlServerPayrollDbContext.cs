using Microsoft.EntityFrameworkCore;
using PayrollSystem.Logic.Configuration;

namespace PayrollSystem.Logic.Contexts.Providers;

public sealed class SqlServerPayrollDbContext(DbContextOptions<SqlServerPayrollDbContext> options) : PayrollDBContext(options, PayrollDatabaseProvider.MSSQL)
{
    protected override string SalaryAdjustmentCodeCollation => "SQL_Latin1_General_CP1_CS_AS";
}