using CommunityToolkit.Mvvm.ComponentModel;

namespace CounterData.Models;

public partial class AppSettings : ObservableObject
{
    [ObservableProperty]
    private bool _isVideoTest = false;

    [ObservableProperty]
    private string _videoFilePath = string.Empty;

    [ObservableProperty]
    private string _dbPath = string.Empty;

    [ObservableProperty]
    private string _selectedCounterCode = string.Empty;

    [ObservableProperty]
    private int _framesCount = 5;

    [ObservableProperty]
    private string _recognitionPath = string.Empty;
}
