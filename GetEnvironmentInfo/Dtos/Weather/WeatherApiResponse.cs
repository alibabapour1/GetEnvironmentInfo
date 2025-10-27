namespace GetEnvironmentInfo.Dtos.Weather;

public record WeatherApiResponse(Coord Coord, MainInfo Main, WindInfo Wind);