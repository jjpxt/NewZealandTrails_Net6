using NewZealandTrails_Net6.Models.Domain;
using System.Text.Json.Serialization;

namespace NewZealandTrails_Net6.Models.DTO;

public class WalkDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public double Length { get; set; }
    public Guid RegionId { get; set; }
    public Guid WalkDifficultyId { get; set; }

    public Region Region { get; set; }
    public WalkDifficulty WalkDifficulty { get; set; }
}
