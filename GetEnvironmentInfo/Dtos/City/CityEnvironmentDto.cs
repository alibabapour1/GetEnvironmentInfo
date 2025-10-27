using GetEnvironmentInfo.Dtos.AirQuality;

namespace GetEnvironmentInfo.Dtos.City;

public record CityEnvironmentDto
{
    public string City { get; init; } = string.Empty;
    public double Temperature { get; init; }
    public int Humidity { get; init; }
    public double WindSpeed { get; init; }
    public int Aqi { get; init; }
    public Components Pollutants { get; init; } = new Components(0, 0, 0, 0,0);
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}