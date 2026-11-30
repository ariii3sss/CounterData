using CounterData.Models;

namespace CounterData.Services.Interfaces;

public interface ISettingsService
{
    void Save(AppSettings settings);

    AppSettings Load();
}
