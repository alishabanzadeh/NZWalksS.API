using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        public async Task<IActionResult> CreateAsync([FromBody] AddWalkRequestDto addWalkRequestDto)
        {
            // map DTO to domain model
           var walkDomainmodel = mapper.Map<Walk>(addWalkRequestDto);
            await walkRepository.CreateAsync(walkDomainmodel);

            // Map Domain model to DTO
            return Ok(mapper.Map<WalkDto>(walkDomainmodel));
        }
    }
}
