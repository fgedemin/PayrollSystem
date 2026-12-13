# Payroll System

A Windows desktop application for tracking employee records, positions, salary adjustments, and pay period calculations with regular and overtime hours.

## Requirements
- Windows OS
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (only if switching from SQLite provider; *optional*)

## Preview
![employees](assets/preview-employees.png)

![creating payroll entry](assets/preview-create-payroll-entry.png)

![payroll reports](assets/preview-payroll-reports.png)

## Quick Start
To run the repo, build and launch with the command:
```powershell
dotnet run --project PayrollSystem.UI
```

## Database Configuration

<picture>
<source media="(prefers-color-scheme: dark)" srcset="assets/entity-relationship-diagram-dark.png">
<source media="(prefers-color-scheme: light)" srcset="assets/entity-relationship-diagram-light.png">
<img alt="Entity Relationship Diagram" src="assets/entity-relationship-diagram-light.png">
</picture>

Database settings can be found in `PayrollSystem.UI/appsettings.json`. By default, the app uses SQLite and applies migrations on startup.
If you want to use SQL Server, just set the database provider to `"MSSQL"` and update the connection string. (`localhost`, `(localdb)\\MSSQLLocalDB`, etc.)

With `AutoMigrate` enabled, the database and tables are created automatically on startup. 

If selecting `MSSQL` and `AutoMigrate` is set to false, run the `Database/SqlServer/Create.sql` first to manually build your database.

## Project Structure
- `PayrollSystem.UI`: WPF Desktop client built with MVVM
- `PayrollSystem.Logic`: Domain models, application managers, and ORM for SQLite and SQL Server
- `Database/`: Sample seed scripts and optional SQL schema for the corresponding Database Providers
- `assets/`: documentation, diagrams, and screenshots

## Contributors
Angelo Raymundo, Romeo Blancia, and Genevieve Arellano