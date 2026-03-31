using AppDeposito.Core.Models;
using AppDeposito.Features.SinUbicar.Models;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace AppDeposito.Features.SinUbicar.Services
{
    public interface ISinUbicarService
    {
        Task<List<string>> ObtenerMarcas(Filtros filtros);
        Task<List<string>> ObtenerFechas(Filtros filtros);
        Task<List<BultoSinUbicar>> ObtenerBultos(Filtros filtros);
        Task CerrarSinUbicar(CierreSinUbicarRequest request);
    }

    public class SinUbicarService : ISinUbicarService
    {
        private readonly string _urlApi;
        private static readonly HttpClient _client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10)
        };
        private readonly ILogger<ISinUbicarService> _logger;
        private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        private readonly IAudioPlayer? _audioPlayer;

        public SinUbicarService(ApiSettings settings, ILogger<ISinUbicarService> logger)
        {
            _urlApi = settings.BaseUrl;
            _logger = logger;
        }

        //Se obtiene listado de marcas por POSICION ingresada
        public async Task<List<string>> ObtenerMarcas(Filtros filtros)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filtros.Posicion))
                    return new List<string>();
                string url = $"{_urlApi}SinUbicar/ObtenerMarcas?Posicion={Uri.EscapeDataString(filtros.Posicion)}";
                var response = await _client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Error HTTP {Status} al obtener marcas.", response.StatusCode);
                    return new List<string>();
                }
                var json = await response.Content.ReadAsStringAsync();
                var marcas = JsonSerializer.Deserialize<List<string>>(json, _serializerOptions);
                return marcas ?? new List<string>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en ObtenerMarcas desde MAUI");
                return new List<string>();
            }
        }
        //Se obtienen Fechas de ingreso por posicion y marca ingresadas
        public async Task<List<string>> ObtenerFechas(Filtros filtros)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filtros.Posicion))
                    return new List<string>();
                string url = $"{_urlApi}SinUbicar/ObtenerFechas?Posicion={Uri.EscapeDataString(filtros.Posicion)}&Marca={Uri.EscapeDataString(filtros.Marca)}";
                var response = await _client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Error HTTP {Status} al obtener marcas.", response.StatusCode);
                    return new List<string>();
                }
                var json = await response.Content.ReadAsStringAsync();
                var fechas = JsonSerializer.Deserialize<List<string>>(json, _serializerOptions);
                return fechas ?? new List<string>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en ObtenerFechas desde MAUI");
                return new List<string>();
            }
        }
        //Se obtienen bultos por triple filtros completos
        public async Task<List<BultoSinUbicar>> ObtenerBultos(Filtros filtros)
        {
            try
            {
                var query = new List<string>();

                if (!string.IsNullOrWhiteSpace(filtros.Posicion))
                    query.Add($"Posicion={Uri.EscapeDataString(filtros.Posicion)}");

                if (!string.IsNullOrWhiteSpace(filtros.Marca))
                    query.Add($"Marca={Uri.EscapeDataString(filtros.Marca)}");

                /*if (filtros.Fecha_Ingr.HasValue)
                    query.Add($"Fecha_Ingr={filtros.Fecha_Ingr.Value:yyyy-MM-dd}");*/
                if (filtros.Fechas_Ingr != null && filtros.Fechas_Ingr.Any())
                {
                    foreach (var fecha in filtros.Fechas_Ingr)
                    {
                        query.Add($"Fechas_Ingr={fecha:yyyy-MM-dd}");
                    }
                }

                string url = $"{_urlApi}SinUbicar/ObtenerBultos";
                if (query.Count > 0)
                    url += "?" + string.Join("&", query);                

                var response = await _client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Error HTTP {Status} al obtener bultos.", response.StatusCode);
                    return new List<BultoSinUbicar>();
                }

                var json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<BultoSinUbicar>>(json, _serializerOptions)
                    ?? new List<BultoSinUbicar>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en ObtenerBultos");
                throw;
            }
        }


        public async Task CerrarSinUbicar(CierreSinUbicarRequest request)
        {
            try
            {
                request.Operador = SesionUsuario.Instancia.NumeroUsuario;
                var uri = new Uri($"{_urlApi}SinUbicar/CierreSinUbicar");
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync(uri, content);
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError("Error de conexión con la API en CerrarSinUbicar: {Ex}", ex.Message);
                throw new InvalidOperationException("No se pudo conectar con la API. Verifique su conexión.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout en la llamada a la API en CerrarSinUbicar");
                throw new InvalidOperationException("La conexión con la API tardó demasiado. Intente nuevamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado en CerrarSinUbicar: {Ex}", ex.Message);
                throw new InvalidOperationException("Ocurrió un error inesperado al consultar el bulto.");
            }
        }


    }
}
