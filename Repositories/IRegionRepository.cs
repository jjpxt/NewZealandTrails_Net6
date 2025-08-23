using NewZealandTrails_Net6.Models.Domain;
using NewZealandTrails_Net6.Models.DTO;

namespace NewZealandTrails_Net6.Repositories;

public interface IRegionRepository
{
    Task<IEnumerable<Region>> GetAllRegionsAsync();
    Task<Region> GetByIdAsync(Guid id);
    Task<Region> CreateAsync(Region region);
    Task<Region?> DeleteAsync(Guid id);
    Task<Region?> UpdateAsync(Guid id, Region region);
}
