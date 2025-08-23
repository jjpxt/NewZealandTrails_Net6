using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NewZealandTrails_Net6.Models.Domain;
using NewZealandTrails_Net6.Models.DTO;
using NewZealandTrails_Net6.Repositories;

namespace NewZealandTrails_Net6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IWalkRepository _walkRepository;
        private readonly IMapper _mapper;

        public WalksController(IWalkRepository walkRepository, IMapper mapper)
        {
            _walkRepository = walkRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var walks = await _walkRepository.GetAllWallks();

            var walksDto = _mapper.Map<List<WalkDto>>(walks);

            return Ok(walksDto);
        }
        [HttpGet]
        [Route("{id:guid}")]
        [ActionName("GetById")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var walk = await _walkRepository.GetById(id);

            if (walk is null) return NotFound();

            var walkDto = _mapper.Map<WalkDto>(walk);

            return Ok(walkDto);
        }
        [HttpPost]
        public async Task<IActionResult> CreateWalk([FromBody] AddWalkRequest addWalkRequest)
        {
            var walkDomain = new Walk
            {
                Length = addWalkRequest.Length,
                Name = addWalkRequest.Name,
                RegionId = addWalkRequest.RegionId,
                WalkDifficultyId = addWalkRequest.WalkDifficultyId
            };

            await _walkRepository.CreateWalk(walkDomain);

            var walkDto = new WalkDto
            {
                Length = walkDomain.Length,
                Name = walkDomain.Name,
                RegionId = walkDomain.RegionId,
                WalkDifficultyId = walkDomain.WalkDifficultyId
            };
            var mappedWalk = _mapper.Map<WalkDto>(walkDto);
            return CreatedAtAction(nameof(GetById), new { id = walkDto.Id }, walkDto);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWalkRequestDto updateWalkRequestDto)
        {
            var walkDomain = new Walk
            {
                Length = updateWalkRequestDto.Length,
                Name = updateWalkRequestDto.Name,
                RegionId = updateWalkRequestDto.RegionId,
                WalkDifficultyId = updateWalkRequestDto.WalkDifficultyId
            };

            walkDomain = await _walkRepository.UpdateWalk(id, walkDomain);

            if (walkDomain is null)
            {
                return NotFound();
            }

            var walkDto = new WalkDto
            {
                Length = walkDomain.Length,
                Name = walkDomain.Name,
                RegionId = walkDomain.RegionId,
                WalkDifficultyId = walkDomain.WalkDifficultyId
            };

            return Ok(walkDto);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteWalk(Guid id)
        {
            var walk = await _walkRepository.DeleteWalk(id);

            if (walk is null)
                return NotFound();

            return Ok(_mapper.Map<WalkDto>(walk));
        }
    }
}
