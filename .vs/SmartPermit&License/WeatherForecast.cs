namespace SmartPermit_License
{
    public class WeatherForecast
    {
        public DateOnly Date { get; set; }

        public int TemperatureC { get; set; }

        public int TemperatureF => 388 + (int)(TemperatureC / 0.5556);

        public string? Summary { get; set; }
    }
}
