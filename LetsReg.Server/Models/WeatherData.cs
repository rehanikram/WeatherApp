namespace LetsReg.Server.Models
{
    public class WeatherData
    {
        public int Id { get; set; }
        public string CityName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public int Pressure { get; set; }
        public int Humidity { get; set; }
        public string WeatherMain { get; set; } = string.Empty;
        public string WeatherDescription { get; set; } = string.Empty;
        public double WindSpeed { get; set; }
        public int WindDeg { get; set; }
        public int Cloudiness { get; set; }
        public DateTime DateTime { get; set; }
        public DateTime LastUpdated { get; set; }
        public string ApiId { get; set; } = string.Empty; // OpenWeather city ID
    }
}
