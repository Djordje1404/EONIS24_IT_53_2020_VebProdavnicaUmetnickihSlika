using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/covertypes")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    [Authorize(Roles = SD.Role_Admin)]
    public class CoverTypeController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LinkGenerator _linkGenerator;
        private readonly IMapper mapper;

        public CoverTypeController(IUnitOfWork unitOfWork, LinkGenerator linkGenerator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _linkGenerator = linkGenerator;
            this.mapper = mapper;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<CoverType>> GetCoverTypes()
        {
            var coverTypes = _unitOfWork.CoverType.GetAll();
            if (coverTypes == null)
            {
                return NoContent();
            }
            return Ok(coverTypes);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{CoverTypeId}")]
        public ActionResult<CoverType> GetCoverType(Guid Id)
        {
            var coverType = _unitOfWork.CoverType.GetById(Id);
            if (coverType == null)
            {
                return NoContent();
            }

            return Ok(coverType);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<CoverType> CreateCoverType([FromBody] CoverType coverType)
        {
            try
            {
                _unitOfWork.CoverType.Create(coverType);
                _unitOfWork.Save();

                string location = _linkGenerator.GetPathByAction("GetCoverType", "CoverType", new { Id = coverType.CoverTypeId });

                return Created(location, coverType);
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
        public ActionResult<CoverType> UpdateCoverType(CoverType coverType)
        {
            try
            {
                var oldCoverType = _unitOfWork.CoverType.GetById(coverType.CoverTypeId);
                if (oldCoverType == null)
                {
                    return NotFound();
                }
                CoverType coverTypeEntity = mapper.Map<CoverType>(coverType);
                mapper.Map(coverTypeEntity, oldCoverType);
                _unitOfWork.Save();
                return Ok(oldCoverType);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{CoverTypeId}")]
        public IActionResult DeleteCoverType(int? id)//string, int, guid??
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("CoverType ID cannot be null.");
                }

                var coverType = _unitOfWork.CoverType.GetFirstOrDefault(u => u.CoverTypeId == id);
                if (coverType == null)
                {
                    return NotFound();
                }

                _unitOfWork.CoverType.Delete(coverType);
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
        public IActionResult GetCoverTypeOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }

    }
}
