using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using PayrollSystem.Logic.Contexts.Providers;

namespace PayrollSystem.Logic.Contexts.Design;

internal sealed class PayrollDesignTimeDbContextFactory : IDesignTimeDbContextFactory<SqlitePayrollDbContext>, IDesignTimeDbContextFactory<SqlServerPayrollDbContext>
{
    public SqlServerPayrollDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SqlServerPayrollDbContext>()
            .UseSqlServer(@"Server=localhost;Database=PayrollDB;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        return new SqlServerPayrollDbContext(options);
    }

    SqlitePayrollDbContext IDesignTimeDbContextFactory<SqlitePayrollDbContext>.CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SqlitePayrollDbContext>()
            .UseSqlite("Data Source=payroll.db")
            .Options;

        return new SqlitePayrollDbContext(options);
    }
}