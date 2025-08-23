using AutoMapper;
using NewZealandTrails_Net6.Models.Domain;
using NewZealandTrails_Net6.Models.DTO;

namespace NewZealandTrails_Net6.Profiles;

public class WalkDifficultyProfile : Profile
{
    public WalkDifficultyProfile()
    {
        CreateMap<WalkDifficulty, WalkDifficultyDto>().ReverseMap();
    }
}
