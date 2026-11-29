using System.Windows;
using Microsoft.Extensions.DependencyInjection;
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

        services.AddSingleton<IWorldStorage, XmlWorldStorage>();
        services.AddSingleton<IWorldStorage, DatabaseWorldStorage>();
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
