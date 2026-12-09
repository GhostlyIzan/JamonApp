using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace JamonApp.Services;

public class EventoIa
{
    [JsonPropertyName("cliente")] public string? Cliente { get; set; }
    [JsonPropertyName("tipo")] public string? Tipo { get; set; }
    [JsonPropertyName("inicio")] public string? Inicio { get; set; }
    [JsonPropertyName("llegada")] public string? Llegada { get; set; }
    [JsonPropertyName("lugar")] public string? Lugar { get; set; }
    [JsonPropertyName("jamones")] public int? Jamones { get; set; }
    [JsonPropertyName("telefono")] public string? Telefono { get; set; }
    [JsonPropertyName("precio")] public double? Precio { get; set; }
    [JsonPropertyName("adelanto")] public double? Adelanto { get; set; }
    [JsonPropertyName("notas")] public string? Notas { get; set; }
}

/// <summary>
/// Lee un mensaje (WhatsApp, correo, nota) y extrae los datos del evento usando la API de Claude.
/// La clave se guarda cifrada en el móvil (SecureStorage) y se introduce en la pestaña Ajustes.
/// </summary>
public class AiService
{
    public const string ClaveStorage = "anthropic_key";
    const string Modelo = "claude-sonnet-5-5";
    static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(45) };

    public static async Task<string?> LeerClaveAsync()
    {
        try { return await SecureStorage.Default.GetAsync(ClaveStorage); }
        catch { var v = Preferences.Default.Get(ClaveStorage, ""); return string.IsNullOrEmpty(v) ? null : v; }
    }

    public static async Task GuardarClaveAsync(string? clave)
    {
        if (string.IsNullOrWhiteSpace(clave))
        {
            try { SecureStorage.Default.Remove(ClaveStorage); } catch { }
            Preferences.Default.Remove(ClaveStorage);
            return;
        }
        try { await SecureStorage.Default.SetAsync(ClaveStorage, clave.Trim()); }
        catch { Preferences.Default.Set(ClaveStorage, clave.Trim()); }
    }

    public async Task<bool> EstaConfiguradaAsync() => !string.IsNullOrWhiteSpace(await LeerClaveAsync());

    public async Task<EventoIa> ExtraerEventoAsync(string mensaje)
    {
        var clave = await LeerClaveAsync();
        if (string.IsNullOrWhiteSpace(clave))
            throw new InvalidOperationException("Falta la clave de la IA. Ponla en la pestaña Ajustes.");

        var hoy = DateTime.Today.ToString("dddd yyyy-MM-dd", Models.Evento.Es);
        var sistema =
            "Eres el asistente de un cortador de jamón profesional en España. " +
            "Del mensaje que te pasan (WhatsApp, correo o nota) extrae los datos del evento. " +
            $"Hoy es {hoy}. Si dicen un día de la semana sin fecha, usa el próximo que llegue. " +
            "Responde SOLO con un objeto JSON, sin texto extra ni markdown, con estas claves: " +
            "cliente, tipo (Boda, Comunión, Bautizo, Cumpleaños, Empresa u Otro), " +
            "inicio (formato yyyy-MM-ddTHH:mm, hora a la que empieza el evento), " +
            "llegada (mismo formato, hora a la que debe estar el cortador; null si no se indica), " +
            "lugar, jamones (número entero; si dicen paletas, cuéntalas como jamones y avísalo en notas), " +
            "telefono, precio (número en euros), adelanto (número en euros), notas. " +
            "Usa null para lo que no aparezca. No inventes datos.";

        var cuerpo = new
        {
            model = Modelo,
            max_tokens = 1000,
            system = sistema,
            messages = new[] { new { role = "user", content = mensaje } }
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages");
        req.Headers.Add("x-api-key", clave.Trim());
        req.Headers.Add("anthropic-version", "2023-06-01");
        req.Content = JsonContent.Create(cuerpo);

        using var resp = await Http.SendAsync(req);
        var texto = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"La IA respondió con error {(int)resp.StatusCode}. Revisa la clave y la conexión.");

        using var doc = JsonDocument.Parse(texto);
        var salida = doc.RootElement.GetProperty("content")[0].GetProperty("text").GetString() ?? "";

        var a = salida.IndexOf('{');
        var b = salida.LastIndexOf('}');
        if (a < 0 || b <= a) throw new InvalidOperationException("No pude entender la respuesta de la IA.");

        return JsonSerializer.Deserialize<EventoIa>(salida[a..(b + 1)])
               ?? throw new InvalidOperationException("La IA no devolvió datos.");
    }
}
