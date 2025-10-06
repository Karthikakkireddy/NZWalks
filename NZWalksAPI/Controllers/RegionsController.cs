using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalksAPI.CustomActionFilter;
using NZWalksAPI.Data;
using NZWalksAPI.Models.Domains;
using NZWalksAPI.Models.DTOs;
using NZWalksAPI.Repositories;
using System.Text.Json;

namespace NZWalksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public RegionsController(NZWalksDbContext dbContext, IRegionRepository regionRepository, IMapper mapper, ILogger<RegionsController> logger)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }


        
        [HttpGet]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> getAll()
        {

            try
            {
                //throw new Exception("This is a custom exception");
                // Get the data from database - Domain Models
                var regionsDomain = await regionRepository.getAllAsync();

                 // Map Domain Model to DTO Model
                var regionsDto = mapper.Map<List<RegionDTO>>(regionsDomain);

                logger.LogInformation($"Finished all fetching : {JsonSerializer.Serialize(regionsDto)}");


                // Return DTOs 
                return Ok(regionsDto);

            }
            catch (Exception ex) 
            {
                logger.LogError(ex, ex.Message );
            }

            return BadRequest("Bad request");
            

        }

       
        [HttpGet("{id}")]
        //[Authorize(Roles = "Reader")]
        //[Route("{id:Guid}")]
        public async Task<IActionResult> getById(Guid id)
        {
           //var region =  dbContext.Regions.Find(id);
            var region = await regionRepository.getByIdAsync(id);
            if (region == null) 
            { 
                return NotFound();
            }

            // Map the Domain Model to RegionDTO
            var regionsDto = mapper.Map<RegionDTO>(region);
            
            // Returning the DTO
            return Ok(regionsDto);
        }



        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> createRegion([FromBody]AddRegionRequestDto addRegionRequestDto)
        {
         
                // Map : DTO -> Domain Model 
                var regionDomainModel = mapper.Map<Region>(addRegionRequestDto);

                // Use Domain Model to create Region
                regionDomainModel = await regionRepository.createRegionAsync(regionDomainModel);

                // Map domian model back to region DTO
                var regionDto = mapper.Map<RegionDTO>(regionDomainModel);

                return CreatedAtAction(nameof(getById), new { id = regionDomainModel.Id }, regionDto);
            
            
        }

        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {
            
                var regionDomain = mapper.Map<Region>(updateRegionRequestDto);

                regionDomain = await regionRepository.updateRegionAsync(id, regionDomain); //
                if (regionDomain == null)
                {
                    return NotFound();
                }


                var regionDto = mapper.Map<RegionDTO>(regionDomain);

                return Ok(regionDto);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> delete([FromRoute] Guid id)
        {
            var regionDomain = await regionRepository.deleteRegionAsync(id);
            if(regionDomain == null)
            {
                return NotFound();
            }

            var deletedRegionDTO =mapper.Map<RegionDTO> (regionDomain);

            return Ok(deletedRegionDTO);
        }
    }

}
