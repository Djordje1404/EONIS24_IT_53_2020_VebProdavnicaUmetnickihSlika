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
    public class ArtistController : ControllerBase
    {
        private readonly IArtistRepository artistRepository;
        private readonly LinkGenerator linkGenerator;
        private readonly IMapper mapper;
        //private readonly IService service;
        private readonly SieveProcessor sieveProcessor;

        public ArtistController(IArtistRepository artistRepository, LinkGenerator linkGenerator, IMapper mapper, SieveProcessor sieveProcessor)
        {
            this.artistRepository = artistRepository;
            this.linkGenerator = linkGenerator;
            this.mapper = mapper;
            this.sieveProcessor = sieveProcessor;
            //service;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [Authorize(Roles = "Admin, Customer")]

        public ActionResult<List<ArtistDto>> GetArtists([FromQuery] SieveModel model)
        {
            var artists = artistRepository.GetArtists();

            if (artists == null)
            {
                return NoContent();
            }

            artists = sieveProcessor.Apply<Artist>(model, artists.AsQueryable()).ToList();
            return Ok(mapper.Map<List<ArtistDto>>(artists));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{artistId}")]
        [Authorize(Roles = "Admin, Customer")]
        public ActionResult<ArtistDto> GetArtist(Guid artistId)
        {
            var artist = artistRepository.GetArtistById(artistId);

            if (artist == null)
            {
                return NotFound("Artist not found.");
            }
            return Ok(mapper.Map<ArtistDto>(artist));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("search")]
        public IActionResult Search(string firstName = null, string lastName = null, DateTime? dateOfBirth = null)
        {
            var artists = artistRepository.FindArtists(firstName, lastName, dateOfBirth);
            if (artists == null || !artists.Any())
            {
                return NotFound("Artist not found.");
            }

            return Ok(artists);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Admin")]
        public ActionResult<ArtistConfirmationDto> CreateArtist([FromBody] ArtistCreationDto artist)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                Artist artistEntity = mapper.Map<Artist>(artist);
                ArtistConfirmation confirmation = artistRepository.CreateArtist(artistEntity);
                artistRepository.SaveChanges();

                string location = linkGenerator.GetPathByAction("GetArtist", "Artist", new { artistId = confirmation.ArtistId });

                return Created(location, mapper.Map<ArtistConfirmationDto>(confirmation));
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
        [Authorize(Roles = "Admin")]
        public ActionResult<ArtistDto> UpdateArtist(ArtistUpdateDto artist)
        {
            try
            {
                var oldArtist = artistRepository.GetArtistById(artist.ArtistId);
                if (oldArtist == null)
                {
                    return NotFound();
                }
                Artist artistEntity = mapper.Map<Artist>(artist);
                mapper.Map(artistEntity, oldArtist);
                artistRepository.SaveChanges();
                return Ok(mapper.Map<ArtistDto>(oldArtist));
            }

            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{artistId}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteArtist(Guid artistId)
        {
            try
            {
                var artist = artistRepository.GetArtistById(artistId);

                if (artist == null)
                {
                    return NotFound();
                }

                artistRepository.DeleteArtist(artistId);
                artistRepository.SaveChanges();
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
