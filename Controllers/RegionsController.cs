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
    }
}
