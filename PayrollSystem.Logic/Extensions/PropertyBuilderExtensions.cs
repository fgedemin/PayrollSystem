using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PayrollSystem.Logic.Configuration;
using System;

namespace PayrollSystem.Logic.Extensions;

internal static class PropertyBuilderExtensions
{
    private static readonly ValueConverter<DateTime, DateTime> SqliteDateConverter = new(v => v.Date, v => v);

    extension (PropertyBuilder builder)
    {
        public PropertyBuilder MapToDate(PayrollDatabaseProvider provider)
        {
            return provider is PayrollDatabaseProvider.SQLite ? builder.HasColumnType("TEXT").HasConversion(SqliteDateConverter) : builder.HasColumnType("date");
        }
    }

    extension(PropertyBuilder<float> builder)
    {
        public PropertyBuilder<float> MapToFloat(PayrollDatabaseProvider provider)
        {
            return builder.HasColumnType(provider is PayrollDatabaseProvider.SQLite ? "REAL" : "float");
        }
    }

    extension(PropertyBuilder<decimal> builder)
    {
        public PropertyBuilder<decimal> MapToDecimal(PayrollDatabaseProvider provider)
        {
            return builder.HasColumnType(provider is PayrollDatabaseProvider.SQLite ? "TEXT" : "decimal(14, 4)");
        }
    }
}
