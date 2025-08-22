using Microsoft.EntityFrameworkCore;
using NewZealandTrails_Net6.Data;
using NewZealandTrails_Net6.Models.Domain;

namespace NewZealandTrails_Net6.Repositories;

public class RegionRepository : IRegionRepository
{
    private readonly NzWalksDbContext _nzWalksDbContext;

    public RegionRepository(NzWalksDbContext nzWalksDbContext)
    {
        _nzWalksDbContext = nzWalksDbContext;
    }

    public async Task<IEnumerable<Region>> GetAllRegionsAsync()
    {
        return await _nzWalksDbContext.Regions.ToListAsync();
    }
}
