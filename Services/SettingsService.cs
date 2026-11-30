using CounterData.Models;
using CounterData.Services.Interfaces;
using System;
using System.IO;
using System.Text.Json;

namespace CounterData.Services;

public class SettingsService : ISettingsService
{
    private readonly string path;

    public SettingsService()
    {
        path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "CounterData"
            );

        Directory.CreateDirectory(path);

        path = Path.Combine(path, "settings.json");
    }

    public void Save(AppSettings settings)
    {
        string json = JsonSerializer.Serialize(settings);
        File.WriteAllText(path, json);
    }

    public AppSettings Load()
    {
        if (!File.Exists(path))
            Save(new AppSettings());

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
        }
        catch
        {
            Save(new AppSettings());
            return new AppSettings();
        }
    }
}
