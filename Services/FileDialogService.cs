using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CounterData.Services.Interfaces;
using System.Threading.Tasks;

namespace CounterData.Services;
public class FileDialogService : IFileDialogService
{
    private readonly Window _window;

    public FileDialogService(Window window)
    {
        _window = window;
    }

    public async Task<string?> PickVideoAsync()
    {
        var filter = new FilePickerFileType("VideoFilter");
        filter.Patterns = new[] { "*.mp4" };

        var files = await _window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите видеофайл",
            AllowMultiple = false,
            FileTypeFilter = new[] {filter}
        });

        if (files.Count == 0)
            return null;

        return files[0].Path.LocalPath;
    }

    public async Task<string?> PickDbAsync()
    {
        var folders = await _window.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Выберите каталог информационной базы 1С",
            AllowMultiple = false
        });

        if (folders.Count == 0)
            return null;

        return folders[0].Path.LocalPath;
    }

    public async Task<string?> PickFolderAsync()
    {
        var folders = await _window.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Выберите каталог сохранений результатов распознавания",
            AllowMultiple = false
        });

        if (folders.Count == 0)
            return null;

        return folders[0].Path.LocalPath;
    }
}
