using GetEnvironmentInfo.Dtos.AirQuality;
using GetEnvironmentInfo.Dtos.Weather;

namespace GetEnvironmentInfo.Client;

public class OpenWeatherClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public OpenWeatherClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OpenWeather:ApiKey"]
                  ?? throw new ArgumentNullException(nameof(configuration), "Missing OpenWeather API key.");
    }

    public async Task<WeatherApiResponse?> GetWeatherAsync(string city)
    {
        var url = $"data/2.5/weather?q={city.Trim()}&appid={_apiKey}&units=metric";
        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        return await response.Content.ReadFromJsonAsync<WeatherApiResponse>();
    }

    public async Task<AirQualityApiResponse?> GetAirQualityAsync(double lat, double lon)
    {
        var url = $"data/2.5/air_pollution?lat={lat}&lon={lon}&appid={_apiKey}";
        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        return await response.Content.ReadFromJsonAsync<AirQualityApiResponse>();
    }
}