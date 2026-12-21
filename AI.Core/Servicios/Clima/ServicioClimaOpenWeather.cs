using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace AI.Core.Servicios.Clima
{
    public class ServicioClimaOpenWeather(HttpClient httpClient, IConfiguration configuration) : IServicioClima
    {
        public async Task<string> ObtenerClima(string ciudad)
        {
            var APIKEY = configuration.GetValue<string>("CLIMA_API_KEY");
            var ciudadURL = Uri.EscapeDataString(ciudad);
            var url = $"https://api.weatherapi.com/v1/current.json?key={APIKEY}&q={ciudadURL}&aqi=no&lang=es";
            var weatherResponse = await httpClient.GetFromJsonAsync<WeatherResponse>(url);
            return $"El clima en {ciudad} es {weatherResponse.current.condition.text}";
        }

        public class WeatherResponse
        {
            [JsonPropertyName("current")]
            public Current current { get; set; }
        }
        public class Current
        {
            [JsonPropertyName("condition")]
            public Condition condition { get; set; }
        }
        public class Condition
        {
            [JsonPropertyName("text")]
            public string text { get; set; }
        }
    }
}
