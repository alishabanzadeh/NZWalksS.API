
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalksS.API.CostumActionFilter;
using NZWalksS.API.Models.Domain;
using NZWalksS.API.Models.Domain.DTO;
using NZWalksS.API.repositories;

namespace NZWalksS.API.Controllers
{
    // /api/walks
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

        public IWalkRepository WalkRepository { get; }



        // create walk
        // post: /api/walks
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> CreateAsync([FromBody] AddWalkRequestDto addWalkRequestDto)
        { 
                // map DTO to domain model
                var walkDomainmodel = mapper.Map<Walk>(addWalkRequestDto);
                await walkRepository.CreateAsync(walkDomainmodel);

                // Map Domain model to DTO
                return Ok(mapper.Map<WalkDto>(walkDomainmodel));
        }

        // Get Walks
        // GET: /api/walks?filteon=Name&filterQuery=Track&sortBy=Name&Ascending=true&pageNumber=1&PageSize=10
        [HttpGet]
        public  async Task<IActionResult> GetAllAsync([FromQuery] string? filterOn,
            [FromQuery] string? filterQuery, [FromQuery] string? sortBy, [FromQuery] bool? isAscending,
            [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10000)
        {
            var walksDomainModel = await walkRepository.GetAllAsync(filterOn,
                filterQuery, sortBy, isAscending ?? true,
                pageNumber, pageSize);

            // Map Domain model to DTO
            return Ok(mapper.Map<List<WalkDto>>(walksDomainModel));
        }

        // Get Walk by Id
        // GET: /api/walks/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walkDomainModel = await walkRepository.GetByIdAsync(id);

            if (walkDomainModel == null)
            {
                return NotFound();
            }

            // Map Domain model to DTO
            return Ok(mapper.Map<WalkDto>(walkDomainModel));
        }

        // Update Walk By Id
        // PUT: /api/walks/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id,
            UpdateWalkRequestDto updateWalkRequestDto)
        {   
            
                // map DTO to domain model
                var walkDomainModel = mapper.Map<Walk>(updateWalkRequestDto);

                walkDomainModel = await walkRepository.UpdateAsync(id, walkDomainModel);

                if (walkDomainModel == null)
                {
                    return NotFound();
                }

                return Ok(mapper.Map<WalkDto>(walkDomainModel));
           
        }

        // Delete Walk By Id
        // DELETE: /api/walks/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var walkDomainModel = await walkRepository.DeleteAsync(id);

            if (walkDomainModel == null)
            {
                return NotFound();
            }

            // Map Domain model to DTO

            return Ok(mapper.Map<WalkDto>(walkDomainModel));
        }

    }
}
 