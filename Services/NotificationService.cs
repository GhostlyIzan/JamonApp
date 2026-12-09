using JamonApp.Models;
#if ANDROID
using Plugin.LocalNotification;
#endif

namespace JamonApp.Services;

public class NotificationService
{
#if ANDROID
    public async Task PedirPermisoAsync()
    {
        try
        {
            if (!await LocalNotificationCenter.Current.AreNotificationsEnabled())
                await LocalNotificationCenter.Current.RequestNotificationPermission();
        }
        catch { /* si falla, la app sigue funcionando sin avisos */ }
    }

    public void Cancelar(int eventoId) =>
        LocalNotificationCenter.Current.Cancel(eventoId * 10 + 1, eventoId * 10 + 2, eventoId * 10 + 3);

    public async Task ProgramarAsync(Evento e)
    {
        Cancelar(e.Id);
        var lugar = string.IsNullOrWhiteSpace(e.Lugar) ? "" : $" en {e.Lugar}";

        await Programar(e.Id * 10 + 1, e.Inicio.Date.AddDays(-1).AddHours(20),
            "Mañana tienes evento",
            $"{e.Titulo}{lugar}. Llegar a las {e.Llegada:HH\\:mm}. {e.Jamones} jamón(es).");

        await Programar(e.Id * 10 + 2, e.Llegada.AddHours(-2),
            "Sal con tiempo",
            $"Tienes que estar a las {e.Llegada:HH\\:mm}: {e.Titulo}{lugar}.");

        if (!e.Cobrado && e.FechaCobro.HasValue && e.Precio > 0)
            await Programar(e.Id * 10 + 3, e.FechaCobro.Value.Date.AddHours(10),
                "Hoy toca cobrar",
                $"{e.Titulo}: pendiente {Evento.Euro(e.Pendiente)}.");
    }

    static async Task Programar(int id, DateTime cuando, string titulo, string texto)
    {
        if (cuando <= DateTime.Now.AddMinutes(1)) return;
        try
        {
            await LocalNotificationCenter.Current.Show(new NotificationRequest
            {
                NotificationId = id,
                Title = titulo,
                Description = texto,
                Schedule = new NotificationRequestSchedule { NotifyTime = cuando }
            });
        }
        catch { }
    }
#else
    // En Windows (solo para probar la app) no se programan avisos.
    public Task PedirPermisoAsync() => Task.CompletedTask;
    public void Cancelar(int eventoId) { }
    public Task ProgramarAsync(Evento e) => Task.CompletedTask;
#endif
}
