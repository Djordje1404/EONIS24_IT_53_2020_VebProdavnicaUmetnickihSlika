using AutoMapper;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;
using VebProdavnicaUmetnickihSlika.Data.Repositories;
using Sieve.Services;
using Sieve.Models;

namespace VebProdavnicaUmetnickihSlika.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json", "application/xml")]
    public class ArtPeriodController : ControllerBase
    {
        private readonly IArtPeriodRepository artPeriodRepository;
        private readonly LinkGenerator linkGenerator;
        private readonly IMapper mapper;
        //private readonly IService service;
        private readonly SieveProcessor sieveProcessor;

        public ArtPeriodController(IArtPeriodRepository artPeriodRepository, LinkGenerator linkGenerator, IMapper mapper, SieveProcessor sieveProcessor)
        {
            this.artPeriodRepository = artPeriodRepository;
            this.linkGenerator = linkGenerator;
            this.mapper = mapper;
            this.sieveProcessor = sieveProcessor;
            //service;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<ArtPeriodDto>> GetArtPeriods([FromQuery] SieveModel model)
        {
            var artPeriods = artPeriodRepository.GetArtPeriods();

            if (artPeriods == null)
            {
                return NoContent();
            }

            artPeriods = sieveProcessor.Apply<ArtPeriod>(model, artPeriods.AsQueryable()).ToList();
            return Ok(mapper.Map<List<ArtPeriodDto>>(artPeriods));


        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{artPeriodId}")]
        public ActionResult<ArtPeriodDto> GetArtPeriod(Guid artPeriodId)
        {
            var artPeriod = artPeriodRepository.GetArtPeriodById(artPeriodId);

            if (artPeriod == null)
            {
                return NotFound("Art period not found.");
            }
            return Ok(mapper.Map<ArtPeriodDto>(artPeriod));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("search")]
        public IActionResult Search(String? name, DateTime? start, DateTime? end)
        {
            var artPeriods = artPeriodRepository.FindArtPeriods(name, start, end);
            if (artPeriods == null || !artPeriods.Any())
            {
                return NotFound("Art period not found.");
            }

            return Ok(artPeriods);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Authorize(Roles = "Admin")]
        public ActionResult<ArtPeriodConfirmationDto> CreateArtPeriod([FromBody] ArtPeriodCreationDto artPeriod)
        {
            try
            {
                ArtPeriod artPeriodEntity = mapper.Map<ArtPeriod>(artPeriod);
                ArtPeriodConfirmation confirmation = artPeriodRepository.CreateArtPeriod(artPeriodEntity);
                artPeriodRepository.SaveChanges();

                string location = linkGenerator.GetPathByAction("GetArtPeriod", "ArtPeriod", new { artPeriodId = confirmation.ArtPeriodId });

                return Created(location, mapper.Map<ArtPeriodConfirmationDto>(confirmation));
            }

            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Create error" + ex.ToString());
            }
        }

        [HttpPut]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Authorize(Roles = "Admin")]
        public ActionResult<ArtPeriodDto> UpdateArtPeriod(ArtPeriodUpdateDto artPeriod)
        {
            try
            {
                var oldArtPeriod = artPeriodRepository.GetArtPeriodById(artPeriod.ArtPeriodId);
                if (oldArtPeriod == null)
                {
                    return NotFound();
                }
                ArtPeriod artPeriodEntity = mapper.Map<ArtPeriod>(artPeriod);
                mapper.Map(artPeriodEntity, oldArtPeriod);
                artPeriodRepository.SaveChanges();
                return Ok(mapper.Map<ArtPeriodDto>(oldArtPeriod));
            }

            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{artPeriodId}")]
        //[Authorize(Roles = "Admin")]
        public IActionResult DeleteArtPeriod(Guid artPeriodId)
        {
            try
            {
                var artPeriod = artPeriodRepository.GetArtPeriodById(artPeriodId);

                if (artPeriod == null)
                {
                    return NotFound();
                }

                artPeriodRepository.DeleteArtPeriod(artPeriodId);
                artPeriodRepository.SaveChanges();
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Delete error");
            }
        }

        [HttpOptions]
        [AllowAnonymous]
        public IActionResult GetArtPeriodOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }



    }
}
