using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CounterData.Services;
using CounterData.ViewModels;
using CounterData.Views;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace CounterData;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();

            var dbService = new DataBaseService();
            var windowService = new WindowService(window, dbService);
            var dialogService = new FileDialogService(window);
            var settingsService = new SettingsService();

            window.DataContext = new MainViewModel(
                windowService, 
                settingsService, 
                dialogService, 
                dbService
            );

            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}