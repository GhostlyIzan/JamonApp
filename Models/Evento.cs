using System.Globalization;
using SQLite;

namespace JamonApp.Models;

public class Evento
{
    public static readonly CultureInfo Es = new("es-ES");
    public static string Euro(double v) => v.ToString("N2", Es) + " €";

    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Cliente { get; set; } = "";
    public string Tipo { get; set; } = "Otro";
    public DateTime Inicio { get; set; } = DateTime.Today.AddHours(14);   // fecha y hora del evento
    public DateTime Llegada { get; set; } = DateTime.Today.AddHours(12);  // hora a la que tiene que estar
    public string Lugar { get; set; } = "";
    public int Jamones { get; set; } = 1;
    public string Telefono { get; set; } = "";
    public double Precio { get; set; }
    public double Adelanto { get; set; }
    public bool Cobrado { get; set; }
    public DateTime? FechaCobro { get; set; }                              // fecha prevista de cobro
    public DateTime FechaAviso { get; set; } = DateTime.Today;             // cuándo se lo avisaron
    public string Notas { get; set; } = "";

    [Ignore] public double Pendiente => Cobrado ? 0 : Math.Max(0, Precio - Adelanto);
    [Ignore] public string Titulo => string.IsNullOrWhiteSpace(Tipo) ? Cliente : $"{Tipo} · {Cliente}";
    [Ignore] public string FechaTexto
    {
        get
        {
            var t = Inicio.ToString("dddd d 'de' MMMM", Es);
            return char.ToUpper(t[0], Es) + t[1..];
        }
    }
    [Ignore] public string Horas => $"Evento a las {Inicio.ToString("HH:mm", Es)} · Llegar a las {Llegada.ToString("HH:mm", Es)}";
    [Ignore] public string JamonesTexto => Jamones == 1 ? "🐖 1 jamón" : $"🐖 {Jamones} jamones";
    [Ignore] public string Etiqueta
    {
        get
        {
            var d = (Inicio.Date - DateTime.Today).Days;
            return d < 0 ? "Pasado" : d == 0 ? "HOY" : d == 1 ? "MAÑANA" : $"En {d} días";
        }
    }
    [Ignore] public string ColorEtiqueta
    {
        get
        {
            var d = (Inicio.Date - DateTime.Today).Days;
            return d < 0 ? "#9E9E9E" : d == 0 ? "#C62828" : d == 1 ? "#EF6C00" : "#6D4C41";
        }
    }
    [Ignore] public int DiasRetraso =>
        !Cobrado && FechaCobro.HasValue && FechaCobro.Value.Date < DateTime.Today
            ? (DateTime.Today - FechaCobro.Value.Date).Days : 0;
    [Ignore] public string CobroTexto =>
        Cobrado ? "✅ Cobrado"
        : Precio <= 0 ? "Sin precio indicado"
        : $"💶 Pendiente {Euro(Pendiente)}";
    [Ignore] public string CobroLinea =>
        FechaCobro is null ? "Sin fecha de cobro prevista"
        : DiasRetraso > 0 ? $"⚠️ Retraso de {DiasRetraso} días (previsto {FechaCobro.Value.ToString("d MMM", Es)})"
        : $"Cobro previsto: {FechaCobro.Value.ToString("d MMM yyyy", Es)}";
    [Ignore] public string ColorCobro => DiasRetraso > 0 ? "#C62828" : "#2E7D32";
    [Ignore] public string PendienteTexto => Euro(Pendiente);
}
