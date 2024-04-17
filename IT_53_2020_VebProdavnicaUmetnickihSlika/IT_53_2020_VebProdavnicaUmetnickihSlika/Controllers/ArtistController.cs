using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/artists")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ArtistController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LinkGenerator _linkGenerator;
        private readonly IMapper mapper;

        public ArtistController(IUnitOfWork unitOfWork, LinkGenerator linkGenerator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _linkGenerator = linkGenerator;
            this.mapper = mapper;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<Artist>> GetArtists()
        {
            var artists = _unitOfWork.Artist.GetAll();
            if (artists == null)
            {
                return NoContent();
            }
            return Ok(artists);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{ArtistId}")]
        public ActionResult<Artist> GetArtist(Guid Id)
        {
            var artist = _unitOfWork.Artist.GetById(Id);
            if (artist == null)
            {
                return NoContent();
            }

            return Ok(artist);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<Artist> CreateArtist([FromBody] Artist artist)
        {
            try
            {
                _unitOfWork.Artist.Create(artist);
                _unitOfWork.Save();

                string location = _linkGenerator.GetPathByAction("GetArtist", "Artist", new { Id = artist.ArtistId });

                return Created(location, artist);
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
        public ActionResult<Artist> UpdateArtist(Artist artist)
        {
            try
            {
                var oldArtist = _unitOfWork.Artist.GetById(artist.ArtistId);
                if (oldArtist == null)
                {
                    return NotFound();
                }
                Artist artistEntity = mapper.Map<Artist>(artist);
                mapper.Map(artistEntity, oldArtist);
                _unitOfWork.Save();
                return Ok(oldArtist);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{ArtistId}")]
        public IActionResult DeleteArtist(int? id)//string, int, guid??
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("Artist ID cannot be null.");
                }

                var artist = _unitOfWork.Artist.GetFirstOrDefault(u => u.ArtistId == id);
                if (artist == null)
                {
                    return NotFound();
                }

                _unitOfWork.Artist.Delete(artist);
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
        public IActionResult GetArtistOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }
    }
}
