using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JamonApp.Models;
using JamonApp.Services;

namespace JamonApp.ViewModels;

public record MesResumen(string Mes, string Detalle, string Ingresos);

public partial class ResumenViewModel(DatabaseService db) : ObservableObject
{
    public ObservableCollection<MesResumen> Meses { get; } = new();

    [ObservableProperty] private int anio = DateTime.Today.Year;
    [ObservableProperty] private int totalEventos;
    [ObservableProperty] private int totalJamones;
    [ObservableProperty] private string cobrado = Evento.Euro(0);
    [ObservableProperty] private string porCobrar = Evento.Euro(0);

    partial void OnAnioChanged(int value) => _ = CargarAsync();

    [RelayCommand] void AnioAnterior() => Anio--;
    [RelayCommand] void AnioSiguiente() => Anio++;

    [RelayCommand]
    async Task CargarAsync()
    {
        var del = (await db.TodosAsync()).Where(e => e.Inicio.Year == Anio).ToList();
        TotalEventos = del.Count;
        TotalJamones = del.Sum(e => e.Jamones);
        Cobrado = Evento.Euro(del.Sum(e => e.Cobrado ? e.Precio : e.Adelanto));
        PorCobrar = Evento.Euro(del.Sum(e => e.Pendiente));

        Meses.Clear();
        foreach (var g in del.GroupBy(e => e.Inicio.Month).OrderBy(g => g.Key))
        {
            var nombre = Evento.Es.DateTimeFormat.GetMonthName(g.Key);
            Meses.Add(new MesResumen(
                char.ToUpper(nombre[0], Evento.Es) + nombre[1..],
                $"{g.Count()} evento(s) · {g.Sum(e => e.Jamones)} jamones",
                Evento.Euro(g.Sum(e => e.Cobrado ? e.Precio : e.Adelanto + e.Pendiente))));
        }
    }
}
