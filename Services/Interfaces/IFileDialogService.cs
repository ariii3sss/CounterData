using System.Threading.Tasks;

namespace CounterData.Services.Interfaces;

public interface IFileDialogService
{
    Task<string?> PickVideoAsync();
    Task<string?> PickDbAsync();
    Task<string?> PickFolderAsync();
}
