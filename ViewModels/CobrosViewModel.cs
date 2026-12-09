using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JamonApp.Models;
using JamonApp.Services;

namespace JamonApp.ViewModels;

public partial class CobrosViewModel(DatabaseService db, NotificationService notif) : ObservableObject
{
    public ObservableCollection<Evento> Pendientes { get; } = new();

    [ObservableProperty] private string total = Evento.Euro(0);
    [ObservableProperty] private string resumen = "";

    [RelayCommand]
    async Task CargarAsync()
    {
        var lista = await db.PendientesAsync();
        Pendientes.Clear();
        foreach (var e in lista) Pendientes.Add(e);
        Total = Evento.Euro(lista.Sum(e => e.Pendiente));
        var retrasados = lista.Count(e => e.DiasRetraso > 0);
        Resumen = lista.Count == 0 ? "No te deben nada 🎉"
            : $"{lista.Count} evento(s) sin cobrar" + (retrasados > 0 ? $" · {retrasados} con retraso" : "");
    }

    [RelayCommand]
    async Task MarcarCobradoAsync(Evento e)
    {
        var ok = await Shell.Current.DisplayAlert("¿Ya lo has cobrado?",
            $"{e.Titulo}: {Evento.Euro(e.Pendiente)}", "Sí, cobrado", "No");
        if (!ok) return;
        e.Cobrado = true;
        await db.GuardarAsync(e);
        await notif.ProgramarAsync(e);
        await CargarAsync();
    }
}
