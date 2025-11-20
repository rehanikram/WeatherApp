namespace LetsReg.Server.Models
{
    public class WeatherQueryParameters
    {
        public string? SearchTerm { get; set; }
        public double? MinTemperature { get; set; }
        public double? MaxTemperature { get; set; }
        public string? SortBy { get; set; } = "CityName"; // CityName, Temperature, LastUpdated, Humidity
        public string? SortOrder { get; set; } = "asc"; // asc or desc
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
