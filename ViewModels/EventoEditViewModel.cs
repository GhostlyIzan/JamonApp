using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JamonApp.Models;
using JamonApp.Services;

namespace JamonApp.ViewModels;

[QueryProperty(nameof(Id), "id")]
public partial class EventoEditViewModel(DatabaseService db, NotificationService notif, AiService ai) : ObservableObject
{
    public List<string> Tipos { get; } = new() { "Boda", "Comunión", "Bautizo", "Cumpleaños", "Empresa", "Otro" };

    [ObservableProperty] private int id;
    [ObservableProperty] private bool esExistente;
    [ObservableProperty] private string titulo = "Nuevo evento";

    [ObservableProperty] private string cliente = "";
    [ObservableProperty] private string? tipo = "Otro";
    [ObservableProperty] private DateTime fechaEvento = DateTime.Today;
    [ObservableProperty] private TimeSpan horaEvento = new(14, 0, 0);
    [ObservableProperty] private TimeSpan horaLlegada = new(12, 0, 0);
    [ObservableProperty] private string lugar = "";
    [ObservableProperty] private string jamonesTxt = "1";
    [ObservableProperty] private string telefono = "";
    [ObservableProperty] private string precioTxt = "";
    [ObservableProperty] private string adelantoTxt = "";
    [ObservableProperty] private bool cobrado;
    [ObservableProperty] private bool tieneFechaCobro;
    [ObservableProperty] private DateTime fechaCobro = DateTime.Today.AddDays(15);
    [ObservableProperty] private DateTime fechaAviso = DateTime.Today;
    [ObservableProperty] private string notas = "";

    [ObservableProperty] private string textoIa = "";
    [ObservableProperty] private string avisoIa = "";
    [ObservableProperty] private bool ocupado;

    async partial void OnIdChanged(int value)
    {
        if (value <= 0) return;
        var e = await db.ObtenerAsync(value);
        if (e is null) return;
        EsExistente = true;
        Titulo = "Editar evento";
        Cliente = e.Cliente; Tipo = e.Tipo;
        FechaEvento = e.Inicio.Date; HoraEvento = e.Inicio.TimeOfDay; HoraLlegada = e.Llegada.TimeOfDay;
        Lugar = e.Lugar; JamonesTxt = e.Jamones.ToString(); Telefono = e.Telefono;
        PrecioTxt = e.Precio == 0 ? "" : e.Precio.ToString(CultureInfo.InvariantCulture);
        AdelantoTxt = e.Adelanto == 0 ? "" : e.Adelanto.ToString(CultureInfo.InvariantCulture);
        Cobrado = e.Cobrado;
        TieneFechaCobro = e.FechaCobro.HasValue;
        if (e.FechaCobro.HasValue) FechaCobro = e.FechaCobro.Value;
        FechaAviso = e.FechaAviso; Notas = e.Notas;
    }

    static double Num(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;
        s = s.Replace("€", "").Trim().Replace(',', '.');
        return double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0;
    }

    Evento Construir() => new()
    {
        Id = Id,
        Cliente = Cliente.Trim(),
        Tipo = Tipo ?? "Otro",
        Inicio = FechaEvento.Date + HoraEvento,
        Llegada = FechaEvento.Date + HoraLlegada,
        Lugar = Lugar.Trim(),
        Jamones = Math.Max(1, (int)Num(JamonesTxt)),
        Telefono = Telefono.Trim(),
        Precio = Num(PrecioTxt),
        Adelanto = Num(AdelantoTxt),
        Cobrado = Cobrado,
        FechaCobro = TieneFechaCobro ? FechaCobro.Date : null,
        FechaAviso = FechaAviso.Date,
        Notas = Notas.Trim()
    };

    [RelayCommand]
    async Task GuardarAsync()
    {
        if (string.IsNullOrWhiteSpace(Cliente))
        {
            await Shell.Current.DisplayAlert("Falta el cliente", "Escribe el nombre del cliente.", "OK");
            return;
        }
        var e = Construir();

        var solapes = await db.SolapesAsync(e);
        if (solapes.Count > 0)
        {
            var lista = string.Join(", ", solapes.Select(s => $"{s.Cliente} (llegar {s.Llegada:HH\\:mm})"));
            var seguir = await Shell.Current.DisplayAlert("¡Ojo, se solapa!",
                $"Ese día ya tienes: {lista}.\n¿Guardar igualmente?", "Guardar", "Cancelar");
            if (!seguir) return;
        }

        await db.GuardarAsync(e);
        await notif.ProgramarAsync(e);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    async Task EliminarAsync()
    {
        if (!await Shell.Current.DisplayAlert("Eliminar evento", "¿Seguro que quieres borrarlo?", "Sí, borrar", "No")) return;
        notif.Cancelar(Id);
        await db.EliminarAsync(new Evento { Id = Id });
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    async Task LlamarAsync()
    {
        if (string.IsNullOrWhiteSpace(Telefono)) return;
        try { PhoneDialer.Default.Open(Telefono); }
        catch { await Shell.Current.DisplayAlert("No se pudo llamar", "Este dispositivo no puede hacer llamadas.", "OK"); }
    }

    [RelayCommand]
    async Task NavegarAsync()
    {
        if (string.IsNullOrWhiteSpace(Lugar)) return;
        await Launcher.Default.OpenAsync("https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(Lugar));
    }

    [RelayCommand]
    async Task CompartirAsync()
    {
        var e = Construir();
        var texto =
            $"Evento: {e.Titulo}\n📅 {e.FechaTexto}\n🕐 Empieza a las {e.Inicio:HH\\:mm}, llego a las {e.Llegada:HH\\:mm}\n" +
            $"📍 {e.Lugar}\n🐖 {e.JamonesTexto}" +
            (e.Precio > 0 ? $"\n💶 Precio acordado: {Evento.Euro(e.Precio)}" : "") +
            (e.Adelanto > 0 ? $" (señal {Evento.Euro(e.Adelanto)})" : "");
        await Share.Default.RequestAsync(new ShareTextRequest { Text = texto, Title = "Compartir evento" });
    }

    [RelayCommand]
    async Task RellenarConIaAsync()
    {
        if (string.IsNullOrWhiteSpace(TextoIa))
        {
            await Shell.Current.DisplayAlert("Pega un mensaje", "Pega arriba el mensaje del cliente.", "OK");
            return;
        }
        Ocupado = true;
        AvisoIa = "";
        try
        {
            var r = await ai.ExtraerEventoAsync(TextoIa);
            Aplicar(r);
            AvisoIa = "✅ Rellenado. Revisa los datos antes de guardar.";
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("No se pudo leer el mensaje", ex.Message, "OK");
        }
        finally { Ocupado = false; }
    }

    void Aplicar(EventoIa r)
    {
        if (!string.IsNullOrWhiteSpace(r.Cliente)) Cliente = r.Cliente;
        if (!string.IsNullOrWhiteSpace(r.Tipo))
            Tipo = Tipos.FirstOrDefault(t => t.Equals(r.Tipo, StringComparison.OrdinalIgnoreCase)) ?? "Otro";
        if (DateTime.TryParse(r.Inicio, CultureInfo.InvariantCulture, DateTimeStyles.None, out var ini))
        {
            FechaEvento = ini.Date;
            HoraEvento = ini.TimeOfDay;
            HoraLlegada = ini.TimeOfDay >= TimeSpan.FromHours(2) ? ini.TimeOfDay - TimeSpan.FromHours(2) : TimeSpan.Zero;
        }
        if (DateTime.TryParse(r.Llegada, CultureInfo.InvariantCulture, DateTimeStyles.None, out var lle))
            HoraLlegada = lle.TimeOfDay;
        if (!string.IsNullOrWhiteSpace(r.Lugar)) Lugar = r.Lugar;
        if (r.Jamones.HasValue) JamonesTxt = r.Jamones.Value.ToString();
        if (!string.IsNullOrWhiteSpace(r.Telefono)) Telefono = r.Telefono;
        if (r.Precio.HasValue) PrecioTxt = r.Precio.Value.ToString(CultureInfo.InvariantCulture);
        if (r.Adelanto.HasValue) AdelantoTxt = r.Adelanto.Value.ToString(CultureInfo.InvariantCulture);
        if (!string.IsNullOrWhiteSpace(r.Notas)) Notas = r.Notas;
        FechaAviso = DateTime.Today;
    }
}
