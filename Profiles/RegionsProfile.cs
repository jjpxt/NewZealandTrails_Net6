using AutoMapper;
using NewZealandTrails_Net6.Models.Domain;
using NewZealandTrails_Net6.Models.DTO;

namespace NewZealandTrails_Net6.Profiles;

public class RegionsProfile : Profile
{
    public RegionsProfile()
    {
        CreateMap<Region, RegionDto>().ReverseMap();
        CreateMap<AddRegionDto, Region>().ReverseMap();
    }
}
