using Microsoft.EntityFrameworkCore;
using NewZealandTrails_Net6.Data;
using NewZealandTrails_Net6.Models.Domain;

namespace NewZealandTrails_Net6.Repositories;

public class WalkRepository : IWalkRepository
{
    private readonly NzWalksDbContext _nzWalksDbContext;

    public WalkRepository(NzWalksDbContext nzWalksDbContext)
    {
        _nzWalksDbContext = nzWalksDbContext;
    }


    public async Task<IEnumerable<Walk>> GetAllWallks()
    {
        return await _nzWalksDbContext.Walks
            .Include(x => x.Region)
            .Include(x => x.WalkDifficulty)
            .ToListAsync();
    }

    public async Task<Walk> GetById(Guid id)
    {
        return await _nzWalksDbContext.Walks
            .Include(x => x.Region)
            .Include(x => x.WalkDifficulty)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Walk> CreateWalk(Walk walk)
    {
        walk.Id = Guid.NewGuid();
        await _nzWalksDbContext.Walks.AddAsync(walk);
        await _nzWalksDbContext.SaveChangesAsync();
        return walk;
    }

    public async Task<Walk> UpdateWalk(Guid id, Walk walk)
    {
        var existingWalk = await _nzWalksDbContext.Walks.FindAsync(id);

        if (existingWalk != null)
        {
            existingWalk.Length = walk.Length;
            existingWalk.Name = walk.Name;
            existingWalk.WalkDifficultyId = walk.WalkDifficultyId;
            existingWalk.RegionId = walk.RegionId;
            await _nzWalksDbContext.SaveChangesAsync();
            return existingWalk;
        }

        return null;
    }

    public async Task<Walk> DeleteWalk(Guid id)
    {
        var existingWalk = await _nzWalksDbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);

        if (existingWalk is null)
            return null;

        _nzWalksDbContext.Walks.Remove(existingWalk);
        await _nzWalksDbContext.SaveChangesAsync();
        return existingWalk;
    }
}
