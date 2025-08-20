namespace WeatherApi.Dtos
{
    public class WeatherResponse
    {
        public string City { get; set; } = string.Empty;
        public DateTime RetrievedAt { get; set; }
        public string Condition { get; set; } = string.Empty;
        public double TemperatureC { get; set; }
        public double TemperatureF => 32 + (TemperatureC * 9 / 5);
    }
}
