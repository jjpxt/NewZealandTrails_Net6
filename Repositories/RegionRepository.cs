using Microsoft.EntityFrameworkCore;
using NewZealandTrails_Net6.Data;
using NewZealandTrails_Net6.Models.Domain;
using NewZealandTrails_Net6.Models.DTO;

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

    public async Task<Region> GetByIdAsync(Guid id)
    {
        return await _nzWalksDbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
    }
    public async Task<Region> CreateAsync(Region region)
    {
        region.Id = Guid.NewGuid();
        await _nzWalksDbContext.Regions.AddAsync(region);
        await _nzWalksDbContext.SaveChangesAsync();
        return region;
    }

    public async Task<Region?> UpdateAsync(Guid id, Region region)
    {
       var existingRegion = await _nzWalksDbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
        if (existingRegion is null) return null;

        existingRegion.Code = region.Code;
        existingRegion.Name = region.Name;
        existingRegion.Area = region.Area;
        existingRegion.Lat = region.Lat;
        existingRegion.Long = region.Long;
        existingRegion.Population = region.Population;

        await _nzWalksDbContext.SaveChangesAsync();
        return existingRegion;
    }

    public async Task<Region?> DeleteAsync(Guid id)
    {
        var region = await _nzWalksDbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);

        if (region is null) return null;

        _nzWalksDbContext.Regions.Remove(region);
        await _nzWalksDbContext.SaveChangesAsync();
        return region;
    }
}
