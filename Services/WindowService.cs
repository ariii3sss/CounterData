using Avalonia.Controls;
using CounterData.Services.Interfaces;
using System;

namespace CounterData.Services;

public class WindowService : IWindowService
{
    private readonly IDataBaseService _dbService;
    private readonly Window _window;

    public WindowService(Window window, IDataBaseService dbService)
    {
        _window = window;
        _dbService = dbService;
        _window.Closing += Closing;
    }

    private void Closing(object? sender, WindowClosingEventArgs e)
    {
        _dbService.Disconnect();
    }

    public void Close()
    {
        _window.Close();
    }

    public void Minimize()
    {
        _window.WindowState = WindowState.Minimized;
    }
}
