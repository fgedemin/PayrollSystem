using Microsoft.EntityFrameworkCore;

namespace PayrollSystem.Logic.Contexts;

internal sealed class PayrollDbContextFactory<TContext>(IDbContextFactory<TContext> contextFactory) : IDbContextFactory<PayrollDBContext>
    where TContext : PayrollDBContext
{
    public PayrollDBContext CreateDbContext()
    {
        return contextFactory.CreateDbContext();
    }
}