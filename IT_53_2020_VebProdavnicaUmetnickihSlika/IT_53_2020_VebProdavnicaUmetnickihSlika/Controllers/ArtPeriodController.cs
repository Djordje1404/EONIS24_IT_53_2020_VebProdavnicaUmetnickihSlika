using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/artperiods")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ArtPeriodController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LinkGenerator _linkGenerator;
        private readonly IMapper mapper;

        public ArtPeriodController(IUnitOfWork unitOfWork, LinkGenerator linkGenerator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _linkGenerator = linkGenerator;
            this.mapper = mapper;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<ArtPeriod>> GetArtPeriods()
        {
            var artPeriods = _unitOfWork.ArtPeriod.GetAll();
            if (artPeriods == null)
            {
                return NoContent();
            }
            return Ok(artPeriods);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{ArtPeriodId}")]
        public ActionResult<ArtPeriod> GetArtPeriod(Guid Id)
        {
            var artPeriod = _unitOfWork.ArtPeriod.GetById(Id);
            if (artPeriod == null)
            {
                return NoContent();
            }

            return Ok(artPeriod);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<ArtPeriod> CreateArtPeriod([FromBody] ArtPeriod artPeriod)
        {
            try
            {
                _unitOfWork.ArtPeriod.Create(artPeriod);
                _unitOfWork.Save();

                string location = _linkGenerator.GetPathByAction("GetArtPeriod", "ArtPeriod", new { Id = artPeriod.ArtPeriodId });

                return Created(location, artPeriod);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Create error");
            }
        }

        [HttpPut]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<ArtPeriod> UpdateArtPeriod(ArtPeriod artPeriod)
        {
            try
            {
                var oldArtPeriod = _unitOfWork.ArtPeriod.GetById(artPeriod.ArtPeriodId);
                if (oldArtPeriod == null)
                {
                    return NotFound();
                }
                ArtPeriod artPeriodEntity = mapper.Map<ArtPeriod>(artPeriod);
                mapper.Map(artPeriodEntity, oldArtPeriod);
                _unitOfWork.Save();
                return Ok(oldArtPeriod);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{ArtPeriodId}")]
        public IActionResult DeleteArtPeriod(int? id)//string, int, guid??
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("ArtPeriod ID cannot be null.");
                }

                var artPeriod = _unitOfWork.ArtPeriod.GetFirstOrDefault(u => u.ArtPeriodId == id);
                if (artPeriod == null)
                {
                    return NotFound();
                }

                _unitOfWork.ArtPeriod.Delete(artPeriod);
                _unitOfWork.Save();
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
