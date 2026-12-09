using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JamonApp.Services;

namespace JamonApp.ViewModels;

public partial class AjustesViewModel(DatabaseService db, NotificationService notif) : ObservableObject
{
    [ObservableProperty] private string claveIa = "";
    [ObservableProperty] private string estadoIa = "";

    [RelayCommand]
    async Task CargarAsync()
    {
        var k = await AiService.LeerClaveAsync();
        ClaveIa = k ?? "";
        EstadoIa = string.IsNullOrWhiteSpace(k) ? "IA sin configurar" : "IA lista ✅";
    }

    [RelayCommand]
    async Task GuardarClaveAsync()
    {
        await AiService.GuardarClaveAsync(ClaveIa);
        await CargarAsync();
    }

    [RelayCommand]
    async Task ExportarAsync()
    {
        var path = Path.Combine(FileSystem.CacheDirectory, $"copia-jamonero-{DateTime.Now:yyyyMMdd}.json");
        await File.WriteAllTextAsync(path, await db.ExportarJsonAsync());
        await Share.Default.RequestAsync(new ShareFileRequest { Title = "Copia de seguridad", File = new ShareFile(path) });
    }

    [RelayCommand]
    async Task ImportarAsync()
    {
        var f = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Elige la copia de seguridad" });
        if (f is null) return;
        if (!await Shell.Current.DisplayAlert("Restaurar copia",
                "Esto reemplaza todos los eventos actuales por los de la copia. ¿Continuar?", "Sí", "No")) return;
        try
        {
            using var s = await f.OpenReadAsync();
            using var r = new StreamReader(s);
            var eventos = await db.ImportarJsonAsync(await r.ReadToEndAsync());
            foreach (var e in eventos) await notif.ProgramarAsync(e);
            await Shell.Current.DisplayAlert("Listo", $"Se restauraron {eventos.Count} eventos.", "OK");
        }
        catch
        {
            await Shell.Current.DisplayAlert("Error", "Ese archivo no es una copia válida.", "OK");
        }
    }
}
