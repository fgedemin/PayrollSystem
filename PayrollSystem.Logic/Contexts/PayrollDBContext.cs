using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PayrollSystem.Logic.Configuration;
using PayrollSystem.Logic.Contexts.Configurations;
using PayrollSystem.Logic.Domain.Employees;
using PayrollSystem.Logic.Domain.PayrollEntries;
using PayrollSystem.Logic.Domain.Positions;
using PayrollSystem.Logic.Domain.SalaryAdjustmentDetails;
using PayrollSystem.Logic.Domain.SalaryAdjustments;
using System.Diagnostics;
using System.Reflection;

namespace PayrollSystem.Logic.Contexts
{
    public abstract partial class PayrollDBContext : DbContext
    {
#if DEBUG
        public static readonly ILoggerFactory DebugLoggerFactory = LoggerFactory.Create(builder => { builder.AddConsole(); });
#endif
        private readonly PayrollDatabaseProvider provider;

        internal DbSet<Employee> Employees { get; set; }
        internal DbSet<Position> Positions { get; set; }
        internal DbSet<PayrollEntry> PayrollEntries { get; set; }
        internal DbSet<SalaryAdjustmentDetail> SalaryAdjustmentDetails { get; set; }
        internal DbSet<SalaryAdjustment> SalaryAdjustments { get; set; }

        protected virtual string SalaryAdjustmentCodeCollation => null;
        protected virtual string PositionNameCollation => null;

        protected PayrollDBContext(DbContextOptions options, PayrollDatabaseProvider provider) : base(options)
        {
            this.provider = provider;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
#if DEBUG
            optionsBuilder.UseLoggerFactory(DebugLoggerFactory);
            optionsBuilder.EnableSensitiveDataLogging(true);
            optionsBuilder.LogTo(message => Debug.WriteLine(message));
#endif
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new EmployeeEntityTypeConfiguration(provider));
            modelBuilder.ApplyConfiguration(new PayrollEntryEntityTypeConfiguration(provider));
            modelBuilder.ApplyConfiguration(new PositionEntityTypeConfiguration(provider));
            modelBuilder.ApplyConfiguration(new SalaryAdjustmentEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new SalaryAdjustmentDetailEntityTypeConfiguration(provider));

            if (string.IsNullOrEmpty(SalaryAdjustmentCodeCollation) is false)
            {
                modelBuilder.Entity<SalaryAdjustment>()
                    .Property(e => e.Code)
                    .UseCollation(SalaryAdjustmentCodeCollation);
            }

            if (string.IsNullOrEmpty(PositionNameCollation) is false)
            {
                modelBuilder.Entity<Position>()
                    .Property(e => e.Name)
                    .UseCollation(PositionNameCollation);
            }

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
