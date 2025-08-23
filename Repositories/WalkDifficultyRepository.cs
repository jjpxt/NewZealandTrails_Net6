using Microsoft.EntityFrameworkCore;
using NewZealandTrails_Net6.Data;
using NewZealandTrails_Net6.Models.Domain;

namespace NewZealandTrails_Net6.Repositories;

public class WalkDifficultyRepository : IWalkDifficultyRepository
{
    private readonly NzWalksDbContext _nzWalksDbContext;

    public WalkDifficultyRepository(NzWalksDbContext nzWalksDbContext)
    {
        _nzWalksDbContext = nzWalksDbContext;
    }

    

    public async Task<IEnumerable<WalkDifficulty>> GetAll()
    {
        return await _nzWalksDbContext.WalkDifficulty.ToListAsync();
    }

    public async Task<WalkDifficulty> GetById(Guid id)
    {
        return await _nzWalksDbContext.WalkDifficulty.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<WalkDifficulty> CreateWalkDifficulty(WalkDifficulty walkDifficulty)
    {
        walkDifficulty.Id = Guid.NewGuid();
        await _nzWalksDbContext.WalkDifficulty.AddAsync(walkDifficulty);
        await _nzWalksDbContext.SaveChangesAsync();
        return walkDifficulty;
    }

    public async Task<WalkDifficulty> UpdateWalkDiff(Guid id, WalkDifficulty walkDifficulty)
    {
        var existingWalkDiff = await _nzWalksDbContext.WalkDifficulty.FindAsync(id);

        if (existingWalkDiff != null)
        {
            existingWalkDiff.Code = walkDifficulty.Code;
            await  _nzWalksDbContext.SaveChangesAsync();
            return existingWalkDiff;
        }

        return null;
    }

    public async Task<WalkDifficulty> DeleteWalkDiff(Guid id)
    {
        var existingWalkDiff = await _nzWalksDbContext.WalkDifficulty.FindAsync(id);
        if (existingWalkDiff != null)
        {
            _nzWalksDbContext.WalkDifficulty.Remove(existingWalkDiff);
            await _nzWalksDbContext.SaveChangesAsync();
            return existingWalkDiff;
        }
        return null;
    }
}
