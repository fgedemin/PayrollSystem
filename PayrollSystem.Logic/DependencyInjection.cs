using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using PayrollSystem.Logic.Application;
using PayrollSystem.Logic.Contexts;
using PayrollSystem.Logic.Contexts.Providers;
using PayrollSystem.Logic.Contracts;
using PayrollSystem.Logic.Domain.Employees;
using PayrollSystem.Logic.Domain.PayrollEntries;
using PayrollSystem.Logic.Domain.SalaryAdjustments;
using PayrollSystem.Logic.Mappers;
using System;

namespace PayrollSystem.Logic
{
    public static class DependencyInjection
    {
        //
        // Unity Container Dependency Injection (for test in PayrollSystem.ConsoleUI)
        //
        //public static IUnityContainer AddDependency(this IUnityContainer container)
        //{
        //    var config = new MapperConfiguration(cfg => cfg.AddProfile(new AutoMapperProfile()));
        //    var options = new DbContextOptionsBuilder<PayrollDBContext>()
        //        .UseSqlServer(@"Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = PayrollDB; Integrated Security = True;")
        //        .EnableSensitiveDataLogging(true)
        //        .LogTo(Console.Write)
        //        .Options;

        //    container.RegisterInstance(config.CreateMapper());
        //    container.RegisterType<PayrollDBContext>(new TransientLifetimeManager(), new InjectionConstructor(options));

        //    return container;
        //}

        public static IServiceCollection AddDependency(this IServiceCollection services, Configuration.PayrollDatabaseProvider provider, string connectionString)
        {
            switch (provider)
            {
                case Configuration.PayrollDatabaseProvider.SQLite:
                    services.AddDbContextFactory<SqlitePayrollDbContext>(o => o.UseSqlite(connectionString), ServiceLifetime.Singleton);
                    services.AddSingleton<IDbContextFactory<PayrollDBContext>, PayrollDbContextFactory<SqlitePayrollDbContext>>();
                    break;

                case Configuration.PayrollDatabaseProvider.MSSQL:
                    services.AddDbContextFactory<SqlServerPayrollDbContext>(o => o.UseSqlServer(connectionString), ServiceLifetime.Singleton);
                    services.AddSingleton<IDbContextFactory<PayrollDBContext>, PayrollDbContextFactory<SqlServerPayrollDbContext>>();
                    break;

                default:
                    throw new NotImplementedException($"Unsupported database provider: '{provider}'.");
            }

            var config = new MapperConfiguration(cfg => cfg.AddProfile(new AutoMapperProfile()), NullLoggerFactory.Instance);

            services.AddSingleton(config.CreateMapper());

            services.AddSingleton<IEmployeeManager, EmployeeManager>();
            services.AddSingleton<IPositionManager, PositionManager>();
            services.AddSingleton<ISalaryAdjustmentManager, SalaryAdjustmentManager>();
            services.AddSingleton<IPayrollManager, PayrollManager>();
            return services;
        }
    }
}
