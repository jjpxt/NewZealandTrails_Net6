using NewZealandTrails_Net6.Models.Domain;

namespace NewZealandTrails_Net6.Repositories;

public interface IWalkRepository
{
    Task<IEnumerable<Walk>> GetAllWallks();
    Task<Walk> GetById(Guid id);
    Task<Walk> CreateWalk(Walk walk);
    Task<Walk> UpdateWalk(Guid id, Walk walk);
    Task<Walk> DeleteWalk(Guid id);
}
