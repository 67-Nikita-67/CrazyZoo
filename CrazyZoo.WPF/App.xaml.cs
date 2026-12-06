using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using CrazyZoo.Core.Storage;
using CrazyZoo.WPF.ViewModels;

namespace CrazyZoo.WPF;

public partial class App : Application
{
    private ServiceProvider? provider;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        const string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;" +
            "Database=CrazyZooEF;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        services.AddDbContextFactory<ZooDbContext>(options =>
            options.UseSqlServer(connectionString));

        var choice = MessageBox.Show(
    "Use Entity Framework Core?\n\nYes - EF Core\nNo - ADO.NET",
    "Database storage",
    MessageBoxButton.YesNo,
    MessageBoxImage.Question);

        services.AddSingleton<IWorldStorage, XmlWorldStorage>();

        if (choice == MessageBoxResult.Yes)
        {
            services.AddSingleton<IWorldStorage, EfWorldStorage>();
        }
        else
        {
            services.AddSingleton<IWorldStorage, DatabaseWorldStorage>();
        }

        services.AddSingleton<IWorldStorage, JsonWorldStorage>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        provider = services.BuildServiceProvider();
        MainWindow = provider.GetRequiredService<MainWindow>();
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        provider?.Dispose();

        base.OnExit(e);
    }
}