using System.Net.Http.Json;
using Excursiones.Web.Models;

namespace Excursiones.Web.Services;

public class OperacionApiClient
{
    private readonly HttpClient _http;
    public OperacionApiClient(HttpClient http) => _http = http;

    public async Task<List<ExcursionViewModel>> GetExcursionesAsync() =>
        await _http.GetFromJsonAsync<List<ExcursionViewModel>>("api/excursiones") ?? new();

    public async Task<List<ReservaViewModel>> GetReservasAsync() =>
        await _http.GetFromJsonAsync<List<ReservaViewModel>>("api/reservas") ?? new();

    public async Task<List<PersonaViewModel>> GetClientesAsync() =>
        await _http.GetFromJsonAsync<List<PersonaViewModel>>("api/personas/clientes") ?? new();

    public async Task<List<PersonaViewModel>> GetGuiasAsync() =>
        await _http.GetFromJsonAsync<List<PersonaViewModel>>("api/personas/guias") ?? new();

    public Task<HttpResponseMessage> CrearReservaAsync(object payload) =>
        _http.PostAsJsonAsync("api/reservas", payload);

    public Task<HttpResponseMessage> RegistrarPagoAsync(PagoFormModel payload) =>
        _http.PostAsJsonAsync("api/reservas/pagos", payload);

    public Task<HttpResponseMessage> CancelarReservaAsync(int id) =>
        _http.PostAsync($"api/reservas/{id}/cancelar", null);

    public Task<HttpResponseMessage> CrearExcursionAsync(ExcursionFormModel payload) =>
        _http.PostAsJsonAsync("api/excursiones", payload);

    public Task<HttpResponseMessage> CrearClienteAsync(ClienteFormModel payload) =>
        _http.PostAsJsonAsync("api/personas/clientes", payload);

    public Task<HttpResponseMessage> CrearGuiaAsync(GuiaFormModel payload) =>
        _http.PostAsJsonAsync("api/personas/guias", payload);
}
