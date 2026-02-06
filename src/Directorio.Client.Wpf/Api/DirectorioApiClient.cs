using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace Directorio.Client.Wpf.Api;

public class DirectorioApiClient
{
    private readonly HttpClient _http;
    private readonly ILogger<DirectorioApiClient> _logger;

    public DirectorioApiClient(HttpClient http, ILogger<DirectorioApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<(bool ok, string message)> CreatePersonaAsync(PersonaCreateDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("POST api/personas Identificacion={Identificacion}", dto.Identificacion);
        var resp = await _http.PostAsJsonAsync("api/personas", dto, ct);

        if (resp.IsSuccessStatusCode) return (true, "Registrado correctamente ✅");

        var body = await resp.Content.ReadAsStringAsync(ct);

        if ((int)resp.StatusCode == 409)
            return (false, "La identificación ya existe.");

        if ((int)resp.StatusCode == 400)
            return (false, "Revisa los datos enviados.");

        return (false, $"Error del servidor: {(int)resp.StatusCode}. {body}");
    }

    public async Task<IReadOnlyList<PersonaDto>> GetPersonasAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("GET api/personas");
        var list = await _http.GetFromJsonAsync<List<PersonaDto>>("api/personas", ct);
        return list ?? new List<PersonaDto>();
    }

    public async Task<IReadOnlyList<FacturaDto>> GetFacturasByPersonaAsync(string identificacionPersona, CancellationToken ct = default)
    {
        _logger.LogInformation("GET api/facturas/{Identificacion}", identificacionPersona);
        var list = await _http.GetFromJsonAsync<List<FacturaDto>>($"api/facturas/{Uri.EscapeDataString(identificacionPersona)}", ct);
        return list ?? new List<FacturaDto>();
    }
}

public class PersonaCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string Identificacion { get; set; } = string.Empty;
}

public class PersonaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string Identificacion { get; set; } = string.Empty;
}

public class FacturaDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Monto { get; set; }
}
