using GetEnvironmentInfo.Client;
using GetEnvironmentInfo.Dtos.AirQuality;
using GetEnvironmentInfo.Dtos.City;

namespace GetEnvironmentInfo.Services;

public class CityEnvironmentService
{
    private readonly OpenWeatherClient _client;

    public CityEnvironmentService(OpenWeatherClient client)
    {
        _client = client;
    }

    public async Task<CityEnvironmentDto?> GetCityEnvironmentAsync(string city)
    {
        var weather = await _client.GetWeatherAsync(city);
        if (weather is null) return null;

        var air = await _client.GetAirQualityAsync(weather.Coord.Lat, weather.Coord.Lon);

        return new CityEnvironmentDto
        {
            City = city,
            Temperature = weather.Main.Temp,
            Humidity = weather.Main.Humidity,
            WindSpeed = weather.Wind.Speed,
            Aqi = air?.List.FirstOrDefault()?.Main.Aqi ?? 0,
            Pollutants = air?.List.FirstOrDefault()?.Components ?? new Components(0,0,0,0, 0),
            Latitude = weather.Coord.Lat,
            Longitude = weather.Coord.Lon
        };
    }
}