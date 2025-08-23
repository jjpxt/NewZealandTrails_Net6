using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NewZealandTrails_Net6.Models.Domain;
using NewZealandTrails_Net6.Models.DTO;
using NewZealandTrails_Net6.Repositories;
using System.Drawing.Drawing2D;

namespace NewZealandTrails_Net6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly IRegionRepository _regionRepository;
        private readonly IMapper _mapper;

        public RegionsController(IRegionRepository regionRepository, IMapper mapper)
        {
            _regionRepository = regionRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRegions()
        {
            var regions = await _regionRepository.GetAllRegionsAsync();

            var regionsDto = _mapper.Map<List<RegionDto>>(regions);

            return Ok(regionsDto);
        }

        [HttpGet]
        [Route("{id:guid}")]
        [ActionName("GetById")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var region = await _regionRepository.GetByIdAsync(id);

            if (region is null) return NotFound();

            var regionDto = _mapper.Map<RegionDto>(region);

            return Ok(regionDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRegion([FromBody] AddRegionDto addRegionDto)
        {
            var regionDomain = _mapper.Map<Region>(addRegionDto);
            var region = await _regionRepository.CreateAsync(regionDomain);

            var newRegion = new Region
            {
                Code = addRegionDto.Code,
                Name = addRegionDto.Name,
                Area = addRegionDto.Area,
                Lat = addRegionDto.Lat,
                Long = addRegionDto.Long,
                Population = addRegionDto.Population
            };

            var mappedRegion = _mapper.Map<AddRegionDto>(newRegion);
            return CreatedAtAction(nameof(GetById), new { id = newRegion.Id }, newRegion);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var region = await _regionRepository.DeleteAsync(id);
            if (region is null) return NotFound();

            var regionDto = new RegionDto
            {
                Code = region.Code,
                Name = region.Name,
                Area = region.Area,
                Lat = region.Lat,
                Long = region.Long,
                Population = region.Population
            };

            return Ok(regionDto);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRegionDto updateRegionDto)
        {
            var region = new Region
            {
                Code = updateRegionDto.Code,
                Name = updateRegionDto.Name,
                Area = updateRegionDto.Area,
                Lat = updateRegionDto.Lat,
                Long = updateRegionDto.Long,
                Population = updateRegionDto.Population
            };

            region = await _regionRepository.UpdateAsync(id, region);
            if (region is null) return NotFound();

            var regionDto = new RegionDto
            {
                Code = region.Code,
                Name = region.Name,
                Area = region.Area,
                Lat = region.Lat,
                Long = region.Long,
                Population = region.Population
            };

            return Ok(regionDto);
        }
    }
}
