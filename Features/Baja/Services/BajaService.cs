using AppDeposito.Core.Models;
using AppDeposito.Features.Baja.Models;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;

namespace AppDeposito.Features.Baja.Services
{
    public interface IBajaService
    {
        Task CierreBaja(ObservableCollection<BultoDTO> bultos);
        Task<BultoDTO> GetBulto(string codigo);
    }
    public  class BajaService : IBajaService
    {
        private readonly string _urlApi;
        private static readonly HttpClient _client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10)
        };
        private readonly ILogger<IBajaService> _logger;
        private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        private readonly IAudioPlayer? _audioPlayer;

        public BajaService(ApiSettings settings, ILogger<IBajaService> logger)
        {
            _logger = logger;
            _urlApi = settings.BaseUrl;
        }

        public async Task<BultoDTO> GetBulto(string codigo)
        {
            var uri = new Uri($"{_urlApi}Baja/ObtenerBulto?codigo={codigo}");
            HttpResponseMessage response;
            try
            {
                response = await _client.GetAsync(uri);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("No se pudo conectar con la API.", ex);
            }

            var content = await response.Content.ReadAsStringAsync();

            // ERROR DESDE LA API
            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var error = JsonSerializer.Deserialize<ApiError>(content,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (!string.IsNullOrWhiteSpace(error?.Mensaje))
                        throw new InvalidOperationException(error.Mensaje);

                    if (!string.IsNullOrWhiteSpace(error?.Message))
                        throw new InvalidOperationException(error.Message);
                }
                catch (JsonException)
                {
                    // JSON no válido
                }
                throw new InvalidOperationException("Error consultando la API.");
            }

            var dto = JsonSerializer.Deserialize<BultoDTO>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (dto == null)
                throw new InvalidOperationException("Respuesta inválida de la API.");

            return dto;
        }


        public async Task CierreBaja(ObservableCollection<BultoDTO> bultos)
        {
            try
            {
                var fecha = DateTime.Now.Date;
                var request = new BajaRequest
                {
                    Operador = SesionUsuario.Instancia.NumeroUsuario,
                    Fecha = fecha,
                    Hora = DateTime.Now.ToString("HH:mm:ss"),
                    Bultos = bultos.ToList(),
                };
                var uri = new Uri($"{_urlApi}Baja/Cierre");
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync(uri, content);
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError("Error de conexión con la API en CerrarControl: {Ex}", ex.Message);
                throw new InvalidOperationException("No se pudo conectar con la API. Verifique su conexión.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout en la llamada a la API en CerrarControl");
                throw new InvalidOperationException("La conexión con la API tardó demasiado. Intente nuevamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado en el CIERRE DE BAJA: {Ex}", ex.Message);
                throw new InvalidOperationException("Ocurrió un error inesperado al Cerrar la Baja. Avisar a sistemas.");
            }
        }



    }
}
