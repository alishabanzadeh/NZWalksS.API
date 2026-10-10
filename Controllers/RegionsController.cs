using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using NZWalksS.API.CostumActionFilter;
using NZWalksS.API.Data;
using NZWalksS.API.Models.Domain;
using NZWalksS.API.Models.Domain.DTO;
using NZWalksS.API.repositories;
using System.Text.Json;

namespace NZWalksS.API.Controllers
{
    // https://localhost:1234/api/region

    [Route("api/[controller]")]
    [ApiController]
    
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        readonly IRegionRepository regionRepository;
        readonly IMapper mapper;
        readonly ILogger<RegionsController> logger;

        public RegionsController(NZWalksDbContext dbContext, IRegionRepository regionRepository, 
            IMapper mapper, ILogger<RegionsController> logger)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }


        // GET ALL REGIONS
        // GET: https://localhost:portnumber/api/regions
        [HttpGet]
       // [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetAll()
        {        
                // Get data from database - domain models
                var regionsDomain = await regionRepository.GetAllAsync();

                return Ok(mapper.Map<List<RegionDto>>(regionsDomain));
           
        }

        // get single region
        // get: https://localhost:portnumber/api/regions/{id}

        [HttpGet]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {

            // var region = dbContext.Regions.Find(id);
            // get region domain model from database
            var regionDomain = await regionRepository.GetByIdAsync(id);


            if (regionDomain == null)
            {
                return NotFound();
            }

            // return dto back to client
            return Ok(mapper.Map<RegionDto>(regionDomain));
        }

        // Post to create new region
        // Post: https://localhost:portnumber/api/regions
        [HttpPost]
        [ValidateModel]
       // [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            
                var regionDomainModel = mapper.Map<Region>(addRegionRequestDto);

                // Use Domain Model to Create Region
                regionDomainModel = await regionRepository.CreateAsync(regionDomainModel);


                // Map Domain model to Dto
                var regionDto = mapper.Map<RegionDto>(regionDomainModel);

                // return response with 201 Created status
                return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);
       
        }


        // Update region
        // PUT: https://localhost:portnumber/api/regions/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<ActionResult> UpdateAsync([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {
                // map dto to domain model
                var regionDomainModel = mapper.Map<Region>(updateRegionRequestDto);


                // Check if region exists
                regionDomainModel = await regionRepository.UpdateAsync(id, regionDomainModel);


                if (regionDomainModel == null)
                {
                    return NotFound();
                }

                // Convet Domain model to Dto
                return Ok(mapper.Map<RegionDto>(regionDomainModel));
        }

        // Delete Region
        // DELETE: https://localhost:portnumber/api/regions/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Writer, Reader")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {

            var regionDomainModel = await regionRepository.DeleteAsync(id);
      

            if(regionDomainModel == null)
            {
                return NotFound();
            }

            // returned deleted Region Back
            // map Domain Model to DTO
            return Ok(mapper.Map<RegionDto>(regionDomainModel));

        }
    }

}    




