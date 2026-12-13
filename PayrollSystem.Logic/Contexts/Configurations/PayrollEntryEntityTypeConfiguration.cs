using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayrollSystem.Logic.Configuration;
using PayrollSystem.Logic.Domain.PayrollEntries;
using PayrollSystem.Logic.Extensions;

namespace PayrollSystem.Logic.Contexts.Configurations
{
    internal sealed class PayrollEntryEntityTypeConfiguration(PayrollDatabaseProvider provider) : IEntityTypeConfiguration<PayrollEntry>
    {
        public void Configure(EntityTypeBuilder<PayrollEntry> builder)
        {
            builder.ToTable("PayrollEntries");

            builder.Property(e => e.ID)
                .HasColumnName("PayrollEntryID");

            builder.Property(e => e.HoursWorked)
                .HasColumnName("HoursWorked")
                .MapToFloat(provider)
                .IsRequired();

            builder.Property(e => e.HoursOvertime)
                .HasColumnName("HoursOvertime")
                .MapToFloat(provider)
                .IsRequired();

            builder.OwnsOne(e => e.Date, d =>
            {
                d.Property(p => p.Start)
                .HasColumnName("StartDate")
                .MapToDate(provider)
                .IsRequired();

                d.Property(p => p.End)
                .HasColumnName("EndDate")
                .MapToDate(provider)
                .IsRequired();
            });

            builder.Navigation(e => e.Date)
                .IsRequired();

            builder.Navigation(e => e.SalaryAdjustmentDetails)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasOne(d => d.CurrentPosition)
                .WithMany(p => p.PayrollEntries)
                .HasForeignKey("CurrentPositionID")
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayrollEntries_Positions")
                .IsRequired();

            builder.HasOne(d => d.Employee)
                .WithMany(p => p.PayrollEntries)
                .HasForeignKey("EmployeeID")
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PayrollEntries_Employees")
                .IsRequired();
        }
    }
}
