

using AppDeposito.Core.Models;
using System.Text.Json;

namespace AppDeposito.Core.Services
{
    public interface IUpdateAppService
    {
        Task<ResultUpdateApp> VerificarActualizacionAsync(string versionActual);
    }

    public class UpdateAppService : IUpdateAppService
    {
        private readonly string _urlApi;
        private static readonly HttpClient _client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10)
        };
        private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public UpdateAppService(ApiSettings settings)
        {
            _urlApi = settings.BaseUrl;
        }

        public async Task<ResultUpdateApp> VerificarActualizacionAsync(string versionActual)
        {
            var uri = new Uri($"{_urlApi}Actualizacion/UpdateApp?version={versionActual}");
            try
            {
                var response = await _client.GetAsync(uri);
                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return new ResultUpdateApp { HayNuevaVersion = false };

                return JsonSerializer.Deserialize<ResultUpdateApp>(json, _serializerOptions)
                       ?? new ResultUpdateApp { HayNuevaVersion = false };
            }
            catch
            {
                return new ResultUpdateApp { HayNuevaVersion = false };
            }
        }


    }
}
