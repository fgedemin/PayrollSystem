namespace PayrollSystem.Logic.Configuration;

public sealed class PayrollDatabaseOptions
{
    public const string SectionName = "Database";
    public PayrollDatabaseProvider Provider { get; set; } = PayrollDatabaseProvider.SQLite;
    public bool AutoMigrate { get; set; } = true;
}