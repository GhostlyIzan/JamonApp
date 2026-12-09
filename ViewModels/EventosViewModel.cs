using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JamonApp.Models;
using JamonApp.Services;
using JamonApp.Views;

namespace JamonApp.ViewModels;

public partial class EventosViewModel(DatabaseService db, NotificationService notif) : ObservableObject
{
    bool _permisoPedido;

    public ObservableCollection<Evento> Eventos { get; } = new();

    [ObservableProperty] private bool verPasados;

    partial void OnVerPasadosChanged(bool value) => _ = CargarAsync();

    [RelayCommand]
    async Task CargarAsync()
    {
        var lista = await db.ListarAsync(VerPasados);
        if (VerPasados) lista = lista.OrderByDescending(e => e.Inicio).ToList();
        Eventos.Clear();
        foreach (var e in lista) Eventos.Add(e);

        if (!_permisoPedido)
        {
            _permisoPedido = true;
            await notif.PedirPermisoAsync();
        }
    }

    [RelayCommand]
    async Task NuevoAsync() => await Shell.Current.GoToAsync(nameof(EventoEditPage));

    [RelayCommand]
    async Task AbrirAsync(Evento e) => await Shell.Current.GoToAsync($"{nameof(EventoEditPage)}?id={e.Id}");
}
