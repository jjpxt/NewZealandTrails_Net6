using NewZealandTrails_Net6.Models.Domain;

namespace NewZealandTrails_Net6.Repositories;

public interface IRegionRepository
{
    Task<IEnumerable<Region>> GetAllRegionsAsync();
}
