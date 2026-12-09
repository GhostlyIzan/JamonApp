using System.Text.Json;
using JamonApp.Models;
using SQLite;

namespace JamonApp.Services;

public class DatabaseService
{
    const double DuracionEventoHoras = 3; // para detectar solapes
    SQLiteAsyncConnection? _db;

    async Task<SQLiteAsyncConnection> Db()
    {
        if (_db != null) return _db;
        _db = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "jamonero.db3"));
        await _db.CreateTableAsync<Evento>();
        return _db;
    }

    public async Task<List<Evento>> ListarAsync(bool incluirPasados)
    {
        var db = await Db();
        var q = db.Table<Evento>();
        if (!incluirPasados)
        {
            var hoy = DateTime.Today;
            q = q.Where(e => e.Inicio >= hoy);
        }
        return await q.OrderBy(e => e.Inicio).ToListAsync();
    }

    public async Task<List<Evento>> TodosAsync() => await (await Db()).Table<Evento>().OrderBy(e => e.Inicio).ToListAsync();

    public async Task<Evento?> ObtenerAsync(int id) =>
        await (await Db()).Table<Evento>().Where(e => e.Id == id).FirstOrDefaultAsync();

    public async Task<List<Evento>> PendientesAsync()
    {
        var l = await (await Db()).Table<Evento>().Where(e => e.Cobrado == false && e.Precio > 0).ToListAsync();
        return l.OrderBy(e => e.FechaCobro ?? e.Inicio).ToList();
    }

    public async Task GuardarAsync(Evento e)
    {
        var db = await Db();
        if (e.Id == 0) await db.InsertAsync(e); else await db.UpdateAsync(e);
    }

    public async Task EliminarAsync(Evento e) => await (await Db()).DeleteAsync(e);

    public async Task<List<Evento>> SolapesAsync(Evento nuevo)
    {
        var db = await Db();
        var dia = nuevo.Inicio.Date;
        var sig = dia.AddDays(1);
        var delDia = await db.Table<Evento>().Where(e => e.Inicio >= dia && e.Inicio < sig && e.Id != nuevo.Id).ToListAsync();
        return delDia.Where(e =>
            nuevo.Llegada < e.Inicio.AddHours(DuracionEventoHoras) &&
            e.Llegada < nuevo.Inicio.AddHours(DuracionEventoHoras)).ToList();
    }

    // ---- Copia de seguridad ----
    public async Task<string> ExportarJsonAsync() =>
        JsonSerializer.Serialize(await TodosAsync(), new JsonSerializerOptions { WriteIndented = true });

    public async Task<List<Evento>> ImportarJsonAsync(string json)
    {
        var lista = JsonSerializer.Deserialize<List<Evento>>(json) ?? new();
        var db = await Db();
        await db.DeleteAllAsync<Evento>();
        foreach (var e in lista) await db.InsertAsync(e);
        return await TodosAsync();
    }
}
