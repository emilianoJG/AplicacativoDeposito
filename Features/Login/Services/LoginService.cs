using AppDeposito.Core.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AppDeposito.Features.Login.Services
{
    public interface ILoginService
    {
        public Task<Usuario> Login(int numero);
    }
    public class LoginService : ILoginService
    {
        private readonly string _urlApi;
        private static readonly HttpClient _client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10)
        };
        private readonly ILogger<LoginService> _logger;
        private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public LoginService(ApiSettings settings, ILogger<LoginService> logger, IAudioPlayer audioPlayer)
        {
            _urlApi = settings.BaseUrl;
            _logger = logger;
        }


        public async Task<Usuario> Login(int numero)
        {
            var uri = new Uri($"{_urlApi}Login?numero={numero}");
            try
            {
                var response = await _client.GetAsync(uri);
                var content = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    if (!string.IsNullOrWhiteSpace(content) && !content.TrimStart().StartsWith("{"))
                    {
                        throw new InvalidOperationException(content.Trim());
                    }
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
                var usuario = JsonSerializer.Deserialize<Usuario>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return usuario!;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error en la coexion con API", ex);
            }
        }


    }
}
