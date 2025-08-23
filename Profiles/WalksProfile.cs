using AutoMapper;
using NewZealandTrails_Net6.Models.Domain;
using NewZealandTrails_Net6.Models.DTO;

namespace NewZealandTrails_Net6.Profiles;

public class WalksProfile : Profile
{
    public WalksProfile()
    {
        CreateMap<Walk, WalkDto>().ReverseMap();
        CreateMap<WalkDifficultyDto, WalkDifficulty>().ReverseMap();
    }
}
