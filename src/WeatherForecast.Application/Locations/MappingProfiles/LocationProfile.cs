using AutoMapper;
using CleanCodePractice.Application.Locations.Models;
using CleanCodePractice.Core.Locations.Entities;

namespace CleanCodePractice.Application.Locations.MappingProfiles
{
    public class LocationProfile : Profile
    {
        public LocationProfile()
        {

            CreateMap<Location, LocationDto>()
                .ForMember(dest => dest.Latitude,
                            e => e.MapFrom(src => src.Coordinates.Latitude))
                .ForMember(dest => dest.Longitude,
                            e => e.MapFrom(src => src.Coordinates.Longitude));
        }
    }
}
