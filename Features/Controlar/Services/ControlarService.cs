using AppDeposito.Core.Models;
using AppDeposito.Features.Controlar.Models;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Net;
using System.Text;
using System.Text.Json;

namespace AppDeposito.Features.Controlar.Services
{
    public interface IControlarService
    {
        Task<List<BultoControlar>> GetBultos(string ubicacion);
        Task<BultoControlar?> AddBultoNew(string codigo);
        Task CerrarControl(ObservableCollection<BultoControlar> bultos, string ubicacion);
    }

    public class ControlarService : IControlarService
    {
        private readonly string _urlApi;
        private static readonly HttpClient _client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10)
        };
        private readonly ILogger<IControlarService> _logger;
        private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        private readonly IAudioPlayer? _audioPlayer;

        public ControlarService(ApiSettings settings, ILogger<IControlarService> logger)
        {
            _urlApi = settings.BaseUrl;
            _logger = logger;
        }

        //busqueda de ubicacion, extraccion de bultos sin fecha de salida
        public async Task<List<BultoControlar>> GetBultos(string ubicacion)
        {
            ubicacion = new string(ubicacion.Where(char.IsLetterOrDigit).ToArray());
            var uri = new Uri($"{_urlApi}Controlar/BultoPorPosicion?posicion={ubicacion}");
            try
            {
                var response = await _client.GetAsync(uri);
                string content = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    try
                    {
                        var errorObj = JsonSerializer.Deserialize<Dictionary<string, string>>(content);
                        if (errorObj != null && errorObj.ContainsKey("message"))
                            throw new InvalidOperationException(errorObj["message"]);
                    }
                    catch { }
                    throw new InvalidOperationException($"Posición {ubicacion} no encontrada.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    try
                    {
                        var json = JsonSerializer.Deserialize<Dictionary<string, string>>(content);
                        if (json != null)
                        {
                            if (json.ContainsKey("mensaje"))
                                throw new InvalidOperationException(json["mensaje"]);
                            if (json.ContainsKey("message"))
                                throw new InvalidOperationException(json["message"]);
                        }
                    }
                    catch { }

                    if (!string.IsNullOrWhiteSpace(content))
                        throw new InvalidOperationException(content);
                    throw new InvalidOperationException("Error consultando la API.");
                }

                var listaBultos = JsonSerializer.Deserialize<List<Bulto>>(content, _serializerOptions)
                                  ?? new List<Bulto>();
                
                return listaBultos.Select(b => new BultoControlar
                {
                    Bultos = b,
                    EsAgregado = false,
                    EsSeleccionado = false,
                    EsFaltante = false
                }).ToList();
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error de conexión en GetBultos");
                throw new InvalidOperationException("No se pudo conectar con la API. Verifique la conexión.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout en GetBultos");
                throw new InvalidOperationException("La conexión con la API tardó demasiado. Intente nuevamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado en GetBultos()");
                throw new InvalidOperationException("Ocurrió un error inesperado al consultar la ubicación.");
            }
        }

        //Busqueda de bulto nuevo en ubicacion
        public async Task<BultoControlar?> AddBultoNew(string codigo)
        {
            var uri = new Uri($"{_urlApi}Controlar/AddBulto?codigo={codigo}");
            var response = await _client.GetAsync(uri);
            var content = await response.Content.ReadAsStringAsync();
            // -------------------------
            // 1) SI LA API DEVUELVE ERROR
            // -------------------------
            if (!response.IsSuccessStatusCode)
            {
                string? mensajeError = null;

                try
                {
                    var dictStr = JsonSerializer.Deserialize<Dictionary<string, string>>(content);
                    if (dictStr != null)
                    {
                        if (dictStr.TryGetValue("mensaje", out var msg1))
                            mensajeError = msg1;
                        if (dictStr.TryGetValue("message", out var msg2))
                            mensajeError = msg2;
                    }
                }
                catch { }

                if (mensajeError == null)
                {
                    try
                    {
                        var dictObj = JsonSerializer.Deserialize<Dictionary<string, object>>(content);
                        if (dictObj != null)
                        {
                            if (dictObj.TryGetValue("mensaje", out var msg1))
                                mensajeError = msg1?.ToString();

                            if (dictObj.TryGetValue("message", out var msg2))
                                mensajeError = msg2?.ToString();
                        }
                    }
                    catch { }
                }
                if (!string.IsNullOrWhiteSpace(mensajeError))
                    throw new InvalidOperationException(mensajeError);
                throw new InvalidOperationException("Error consultando la API.");
            }

            // -------------------------
            // 2) EL BULTÓ SE OBTUVO BIEN
            // -------------------------
            var dto = JsonSerializer.Deserialize<Bulto>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (dto == null)
                throw new InvalidOperationException("Respuesta inválida de la API.");
            return new BultoControlar
            {
                Bultos = dto,
                EsAgregado = true,
                EsSeleccionado = false,
                EsFaltante = false
            };
        }



        public async Task CerrarControl(ObservableCollection<BultoControlar> bultos, string ubicacion)
        {
            try
            {
                ubicacion = new string(ubicacion.Where(char.IsLetterOrDigit).ToArray());
                var request = new CierreControlRequest
                {
                    Operador = SesionUsuario.Instancia.NumeroUsuario,
                    PosicionSeleccionada = ubicacion,
                    Bultos = bultos.ToList()
                };
                var uri = new Uri($"{_urlApi}Controlar/CierreControl");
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
                _logger.LogError(ex, "Error inesperado en CerrarControl: {Ex}", ex.Message);
                throw new InvalidOperationException("Ocurrió un error inesperado al consultar el bulto.");
            }

        }
    }
}
