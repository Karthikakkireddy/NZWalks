using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalksAPI.CustomActionFilter;
using NZWalksAPI.Models.Domains;
using NZWalksAPI.Models.DTOs;
using NZWalksAPI.Repositories;
using System.Net;

namespace NZWalksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository walkRepository;

        public WalksController(IMapper mapper, IWalkRepository walkRepository)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
        }

        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> addWalks([FromBody] AddWalkDto walkDto)
        {
                var walkDomain = mapper.Map<Walk>(walkDto);
                var savedWalkDomain = await walkRepository.addWalkAsync(walkDomain);

                var savedWalkDto = mapper.Map<WalkDto>(savedWalkDomain);

                return Ok(savedWalkDto);
        }



        [HttpGet]
        public async Task<IActionResult> getAllWalks
        (   [FromQuery] string? filterOn, [FromQuery] string? filterQuery, 
            [FromQuery] string? sortBy , [FromQuery] string? sortOrder = "asc", 
            [FromQuery] int currentPage = 1, [FromQuery] int pageSize = 4)
        {
                var walkListDomain = await walkRepository.listWalksAsync(filterOn, filterQuery, sortBy, sortOrder, currentPage, pageSize);
                var walkDto = mapper.Map<List<WalkDto>>(walkListDomain);

                  throw new Exception("This is a new exception");
                return Ok(walkDto);
            
        }


        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> getWalkById([FromRoute]Guid id)
        {
            var walkDomain = await walkRepository.getWalkById(id);
            if(walkDomain == null)
            {
                return NotFound(); 
            }
            var walkDto = mapper.Map<WalkDto>(walkDomain);
            return Ok(walkDto);
        }

        [HttpPut("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> updateWalkById([FromRoute]Guid id, [FromBody] UpdateWalkRequestDto walkDto)
        {
            if (ModelState.IsValid) 
            {
                var walkDomain = mapper.Map<Walk>(walkDto);
                var updatedWalkDomain = await walkRepository.updateWalkAsync(id, walkDomain);
                var updatedWalkDto = mapper.Map<WalkDto>(updatedWalkDomain);
                return Ok(updatedWalkDto);
            }
            else
            {
                return BadRequest(ModelState);
            }
           
        }


        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> deleteWalk([FromRoute]Guid id)
        {
            var deletedWalk = await walkRepository.deleteWalkAsync(id);
            var deletedWalkDto = mapper.Map<WalkDto>(deletedWalk);
            return Ok(deletedWalkDto);
        }

    }
}
