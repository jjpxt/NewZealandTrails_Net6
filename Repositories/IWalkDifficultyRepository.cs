using NewZealandTrails_Net6.Models.Domain;

namespace NewZealandTrails_Net6.Repositories;

public interface IWalkDifficultyRepository
{
    Task<IEnumerable<WalkDifficulty>> GetAll();
    Task<WalkDifficulty> GetById(Guid id);
    Task<WalkDifficulty> CreateWalkDifficulty(WalkDifficulty walkDifficulty);
    Task<WalkDifficulty> UpdateWalkDiff(Guid id, WalkDifficulty walkDifficulty);
    Task<WalkDifficulty> DeleteWalkDiff(Guid id);
}
