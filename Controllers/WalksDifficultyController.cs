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
    public class WalksDifficultyController : ControllerBase
    {
        private readonly IWalkDifficultyRepository _walkDifficultyRepository;
        private readonly IMapper _mapper;

        public WalksDifficultyController(IWalkDifficultyRepository walkDifficultyRepository, IMapper mapper)
        {
            _walkDifficultyRepository = walkDifficultyRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var walkDiff = await _walkDifficultyRepository.GetAll();
            var mappedWalk = _mapper.Map<List<WalkDifficulty>>(walkDiff);
            return Ok(mappedWalk);
        }

        [HttpGet]
        [Route("{id:guid}")]
        [ActionName("GetById")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walkDiff = await _walkDifficultyRepository.GetById(id);

            if (walkDiff is null)
                return NotFound();

            var mappedWalkDiff = _mapper.Map<WalkDifficulty>(walkDiff);
            return Ok(mappedWalkDiff);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWalkDiff(AddWalkDiffReq addWalkDiffReq)
        {
            var walkDiffDomain = new WalkDifficulty
            {
                Code = addWalkDiffReq.Code
            };

            walkDiffDomain = await _walkDifficultyRepository.CreateWalkDifficulty(walkDiffDomain);

            var mappedWalk = _mapper.Map<WalkDifficultyDto>(walkDiffDomain);
            return CreatedAtAction(nameof(GetById), new { id = mappedWalk.Id }, mappedWalk);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWalkDiffRequestDto updateWalkDiffRequestDto)
        {
            var walkDomain = new WalkDifficulty
            {
                Code = updateWalkDiffRequestDto.Code
            };

            walkDomain = await _walkDifficultyRepository.UpdateWalkDiff(id, walkDomain);

            if (walkDomain is null)
                return NotFound();

            var walkDto = new WalkDifficultyDto
            {
                Code = walkDomain.Code
            };

            return Ok(walkDto);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            var walkDiff = await _walkDifficultyRepository.DeleteWalkDiff(id);
            if (walkDiff is null) return NotFound();
            var mappedWalkDiff = _mapper.Map<WalkDifficultyDto>(walkDiff);
            return Ok(mappedWalkDiff);
        }
    }
}
