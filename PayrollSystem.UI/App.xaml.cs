using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PayrollSystem.Logic;
using PayrollSystem.Logic.Application;
using PayrollSystem.Logic.Configuration;
using PayrollSystem.Logic.Contexts;
using PayrollSystem.Logic.Contracts;
using PayrollSystem.Logic.Domain.Employees;
using PayrollSystem.Logic.Domain.PayrollEntries;
using PayrollSystem.Logic.Domain.SalaryAdjustments;
using PayrollSystem.UI.Contracts.Services;
using PayrollSystem.UI.Contracts.Views;
using PayrollSystem.UI.Services;
using PayrollSystem.UI.ViewModels;
using PayrollSystem.UI.Views;
using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;

namespace PayrollSystem.UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IHost host;

        public T GetService<T>()
            where T : class
        {
            return host.Services.GetService(typeof(T)) as T;
        }

        public App()
        {
            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement), new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));
        }

        private async void OnStartup(object sender, StartupEventArgs e)
        {
            host = Host.CreateDefaultBuilder(e.Args)
                .ConfigureAppConfiguration(c =>
                {
                    c.SetBasePath(AppContext.BaseDirectory);
                })
                .ConfigureServices(ConfigureServices)
                .Build();

            var dbOptions = host.Services.GetRequiredService<IOptions<PayrollDatabaseOptions>>().Value;

            if (dbOptions.AutoMigrate)
            {
                using var scope = host.Services.CreateScope();
                using var db = scope.ServiceProvider.GetRequiredService<IDbContextFactory<PayrollDBContext>>().CreateDbContext();

                db.Database.Migrate();
            }

            await host.StartAsync();
        }

        private async void OnExit(object sender, ExitEventArgs e)
        {
            await host.StopAsync();
            host.Dispose();
            host = null;
        }

        private void ConfigureServices(HostBuilderContext context, IServiceCollection services)
        {
            services.AddHostedService<ApplicationHostService>();

            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IPageService, PageService>();

            var section = context.Configuration.GetSection(PayrollDatabaseOptions.SectionName);
            services.Configure<PayrollDatabaseOptions>(section);

            var dbOptions = section.Get<PayrollDatabaseOptions>() ?? new PayrollDatabaseOptions();
            var connString = context.Configuration.GetConnectionString(dbOptions.Provider.ToString()) ?? throw new InvalidOperationException($"Missing connection string for '{dbOptions.Provider}'.");
            
            services.AddDependency(dbOptions.Provider, connString);

            services.AddTransient<IShellWindow, ShellWindow>();
            services.AddTransient<ShellViewModel>();

            services.AddTransient<EmployeePage>();
            services.AddTransient<EmployeeViewModel>();

            services.AddTransient<ModifyEmployeePage>();
            services.AddTransient<ModifyEmployeeViewModel>();

            services.AddTransient<PositionPage>();
            services.AddTransient<PositionViewModel>();

            services.AddTransient<ModifyPositionPage>();
            services.AddTransient<ModifyPositionViewModel>();

            services.AddTransient<SalaryAdjustmentPage>();
            services.AddTransient<SalaryAdjustmentViewModel>();

            services.AddTransient<ModifySalaryAdjustmentPage>();
            services.AddTransient<ModifySalaryAdjustmentViewModel>();

            services.AddTransient<PayrollEntrySelectPage>();
            services.AddTransient<PayrollEntrySelectViewModel>();

            services.AddTransient<PayrollEntryFillPage>();
            services.AddTransient<PayrollEntryFillViewModel>();

            services.AddTransient<PayrollReportsPage>();
            services.AddTransient<PayrollReportsViewModel>();
        }
    }
}
