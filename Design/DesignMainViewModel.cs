using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CounterData.Design;

public partial class DesignMainViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isRecognition = true;

    [ObservableProperty]
    private bool _isSettings = false;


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
}
