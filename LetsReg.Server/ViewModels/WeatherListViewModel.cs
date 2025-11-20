namespace LetsReg.Server.ViewModels
{
    public class WeatherListViewModel
    {
        public int Id { get; set; }
        public string CityName { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public string WeatherDescription { get; set; } = string.Empty;
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
