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
    public class CoverTypeController : ControllerBase
    {
        private readonly ICoverTypeRepository coverTypeRepository;
        private readonly LinkGenerator linkGenerator;
        private readonly IMapper mapper;
        private readonly SieveProcessor sieveProcessor;
        //private readonly IService service;

        public CoverTypeController(ICoverTypeRepository coverTypeRepository, LinkGenerator linkGenerator, IMapper mapper, SieveProcessor sieveProcessor)
        {
            this.coverTypeRepository = coverTypeRepository;
            this.linkGenerator = linkGenerator;
            this.mapper = mapper;
            this.sieveProcessor = sieveProcessor;
            this.sieveProcessor = sieveProcessor;
            //service;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<CoverTypeDto>> GetCoverTypes([FromQuery] SieveModel model)
        {
            var coverTypes = coverTypeRepository.GetCoverTypes();

            if (coverTypes == null)
            {
                return NoContent();
            }

            coverTypes = sieveProcessor.Apply<CoverType>(model, coverTypes.AsQueryable()).ToList();
            return Ok(mapper.Map<List<CoverTypeDto>>(coverTypes));


        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{coverTypeId}")]
        public ActionResult<CoverTypeDto> GetCoverType(Guid coverTypeId)
        {
            var coverType = coverTypeRepository.GetCoverTypeById(coverTypeId);

            if (coverType == null)
            {
                return NotFound("Cover type not found.");
            }
            return Ok(mapper.Map<CoverTypeDto>(coverType));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("search")]
        public IActionResult Search(String? name)
        {
            var covers = coverTypeRepository.FindCoverType(name);
            if (covers == null || !covers.Any())
            {
                return NotFound("Cover type not found.");
            }

            return Ok(covers);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Authorize(Roles = "Admin")]
        public ActionResult<CoverTypeConfirmationDto> CreateCoverType([FromBody] CoverTypeCreationDto coverType)
        {
            try
            {
                CoverType coverTypeEntity = mapper.Map<CoverType>(coverType);
                CoverTypeConfirmation confirmation = coverTypeRepository.CreateCoverType(coverTypeEntity);
                coverTypeRepository.SaveChanges();

                string location = linkGenerator.GetPathByAction("GetCoverType", "CoverType", new { coverTypeId = confirmation.CoverTypeId });

                return Created(location, mapper.Map<CoverTypeConfirmationDto>(confirmation));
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
        public ActionResult<CoverTypeDto> UpdateCoverType(CoverTypeUpdateDto coverType)
        {
            try
            {
                var oldCoverType = coverTypeRepository.GetCoverTypeById(coverType.CoverTypeId);
                if (oldCoverType == null)
                {
                    return NotFound();
                }
                CoverType coverTypeEntity = mapper.Map<CoverType>(coverType);
                mapper.Map(coverTypeEntity, oldCoverType);
                coverTypeRepository.SaveChanges();
                return Ok(mapper.Map<CoverTypeDto>(oldCoverType));
            }

            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{coverTypeId}")]
        //[Authorize(Roles = "Admin")]
        public IActionResult DeleteCoverType(Guid coverTypeId)
        {
            try
            {
                var coverType = coverTypeRepository.GetCoverTypeById(coverTypeId);

                if (coverType == null)
                {
                    return NotFound();
                }

                coverTypeRepository.DeleteCoverType(coverTypeId);
                coverTypeRepository.SaveChanges();
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Delete error");
            }
        }

        [HttpOptions]
        [AllowAnonymous]
        public IActionResult GetCoverTypeOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }



    }
}
