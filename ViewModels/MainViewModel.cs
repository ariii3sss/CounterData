using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CounterData.Models;
using CounterData.Services.Interfaces;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Globalization;
using System.Collections.Generic;
using System;
using System.Linq;

namespace CounterData.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IWindowService _windowService;
    private readonly ISettingsService _settingsService;
    private readonly IFileDialogService _dialogService;
    private readonly IDataBaseService _dbService;

    [ObservableProperty]
    private bool _isRecognition = true;
    [ObservableProperty]
    private bool _isSettings = false;
    [ObservableProperty]
    private bool _isConnectDb = false;
    [ObservableProperty]
    private AppSettings _appSettings = new AppSettings();
    [ObservableProperty]
    private string _errConnect = string.Empty;
    [ObservableProperty]
    private IEnumerable<string> _counters;
    [ObservableProperty]
    private int _selectedCounterIndex = -1;
    [ObservableProperty]
    private Counter _selectedCounter = new Counter { Name = "Счётчик не задан" };

    public MainViewModel(IWindowService windowService, 
                         ISettingsService settingsService, 
                         IFileDialogService dialogService,
                         IDataBaseService dbService)
    {
        _windowService = windowService;
        _settingsService = settingsService;
        _dialogService = dialogService;
        _dbService = dbService;

        LoadSettings();
    }

    private void LoadSettings()
    {
        AppSettings = _settingsService.Load();

        if(AppSettings.DbPath != string.Empty)
            ConnectDb();
    }

    [RelayCommand]
    private void RecognitionPanel()
    {
        if (IsRecognition == false)
        {
            IsRecognition = true;
            IsSettings = false;
        }
    }

    [RelayCommand]
    private void SettingsPanel()
    {
        if (IsSettings == false)
        {
            IsSettings = true;
            IsRecognition = false;
        }
    }

    [RelayCommand]
    private void Close()
    {
        _windowService.Close();
    }

    [RelayCommand]
    private void Minimize()
    {
        _windowService.Minimize();
    }

    [RelayCommand]
    private async Task PickVideoFile()
    {
        AppSettings.VideoFilePath = await _dialogService.PickVideoAsync() ?? string.Empty;
    }

    [RelayCommand]
    private async Task PickDb()
    {
        AppSettings.DbPath = await _dialogService.PickDbAsync() ?? string.Empty;
    }

    [RelayCommand]
    private async Task PickFolder()
    {
        AppSettings.RecognitionPath = await _dialogService.PickFolderAsync() ?? string.Empty;
    }

    [RelayCommand]
    private void ConnectDb()
    {
        var connect = _dbService.Connect(AppSettings.DbPath);

        if(connect.isSuccess)
        {
            var valid = _dbService.ValidateConfig();

            ErrConnect = String.Join("\n",valid.errValidate);

            IsConnectDb = valid.isSuccess;

            if (valid.errValidate.Count > 0)
            {
                DisconnectDb();
            }
            else
            {
                LoadedCounters();
            }
        }
        else
        {
            IsConnectDb = connect.isSuccess;
            ErrConnect = connect.errConnect;
        }
    }

    private void LoadedCounters()
    {
        List<Counter>? counters = _dbService.GetCounters();
        if (counters == null)
        {
            ErrConnect = "Ошибка загрузки списка счетчиков\nЗапрос вернул пустой список";
            DisconnectDb();
        }
        else
        {
            Counters = counters.Select(s => s.Name).ToList();

            if(AppSettings.SelectedCounterCode == string.Empty)
            {
                SelectedCounterIndex = 0;
                SelectedCounter = counters[0];
                AppSettings.SelectedCounterCode = SelectedCounter.Code;
                _settingsService.Save(AppSettings);
            }
            else
            {
                SelectedCounter = counters.FirstOrDefault(f => f.Code == AppSettings.SelectedCounterCode) ?? counters[0];
                SelectedCounterIndex = counters.IndexOf(SelectedCounter);
                AppSettings.SelectedCounterCode = SelectedCounter.Code;
                _settingsService.Save(AppSettings);
            }
        }
    }

    [RelayCommand]
    private void DisconnectDb()
    {
        _dbService.Disconnect();
        IsConnectDb = false;
        SelectedCounter = new Counter { Name = "Счётчик не задан" };
        SelectedCounterIndex = -1;
        Counters = new List<string>();
    }

    [RelayCommand]
    private void SaveSettings()
    {
        _settingsService.Save(AppSettings);
    }
}
