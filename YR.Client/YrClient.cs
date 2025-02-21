using System.Net.Http.Json;
using YR.Client.Model;

namespace YR.Client;

public class YrClient : IDisposable
{
    private const string BaseUrl = $"https://api.met.no/";

    private readonly HttpClient _httpClient;

    public YrClient()
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent",
            "AiChatBotWithFunctions (mantvydas.rekevicius@tietoevry.com)");
        _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    public async Task<WeatherDetails> GetWeatherForecast(string latitude, string longitude)
    {
        var response =
            await _httpClient.GetFromJsonAsync<WeatherDto>(
                $"/weatherapi/locationforecast/2.0/compact?lat={latitude}&lon={longitude}");

        // TODO: return Instant tnat is closes to current time

        return response.Properties.TimeSeries[0].Data.Instant.Details;
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}