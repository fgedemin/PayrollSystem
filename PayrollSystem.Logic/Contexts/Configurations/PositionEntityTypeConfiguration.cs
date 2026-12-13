using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayrollSystem.Logic.Configuration;
using PayrollSystem.Logic.Domain.Positions;
using PayrollSystem.Logic.Extensions;

namespace PayrollSystem.Logic.Contexts.Configurations
{
    internal sealed class PositionEntityTypeConfiguration(PayrollDatabaseProvider provider) : IEntityTypeConfiguration<Position>
    {
        public void Configure(EntityTypeBuilder<Position> builder)
        {
            builder.ToTable("Positions");

            builder.HasIndex(e => e.Name, "IX_Positions")
                .IsUnique();

            builder.Property(e => e.ID)
                .HasColumnName("PositionID");

            builder.Property(e => e.Name)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(64);

            builder.Property(e => e.RatePerHour)
                .HasColumnName("RatePerHour")
                .MapToDecimal(provider)
                .IsRequired();
        }
    }
}
