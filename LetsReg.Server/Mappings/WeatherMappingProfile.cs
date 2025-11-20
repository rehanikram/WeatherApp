using AutoMapper;
using LetsReg.Server.Models;
using LetsReg.Server.ViewModels;

namespace LetsReg.Server.Mappings
{
    public class WeatherMappingProfile : Profile
    {
        public WeatherMappingProfile()
        {
            CreateMap<WeatherData, WeatherListViewModel>();
            CreateMap<WeatherData, WeatherDetailViewModel>();
        }
    }
}
