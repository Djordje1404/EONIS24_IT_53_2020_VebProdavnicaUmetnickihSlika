using AutoMapper;
using VebProdavnicaUmetnickihSlika.Data.Repositories;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using VebProdavnicaUmetnickihSlika.Models.DTO;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Data;
using Sieve.Services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Sieve.Models;

namespace VebProdavnicaUmetnickihSlika.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json", "application/xml")]
    
    public class AdminController : ControllerBase
    {
        private readonly IAdminRepository adminRepository;
        private readonly LinkGenerator linkGenerator;
        private readonly IMapper mapper;
        private readonly ApplicationDBContext context;
        private readonly SieveProcessor sieveProcessor;
        //private readonly IService service;

        public AdminController(IAdminRepository adminRepository, LinkGenerator linkGenerator, IMapper mapper, ApplicationDBContext context, SieveProcessor sieveProcessor)
        {
            this.adminRepository = adminRepository;
            this.linkGenerator = linkGenerator;
            this.mapper = mapper;
            this.context = context;
            this.sieveProcessor = sieveProcessor;
            //service;
        }

        [HttpGet]
        [HttpHead]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<AdminDto>> GetAdmins([FromQuery] SieveModel model)
        {
            var admins = adminRepository.GetAdmins();

            if (admins == null)
            {
                return NoContent();
            }

            admins = sieveProcessor.Apply<Admin>(model, admins.AsQueryable()).ToList();
            return Ok(mapper.Map<List<AdminDto>>(admins));


        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{adminId}")]
        [Authorize(Roles = "Admin")]
        public ActionResult<AdminDto> GetAdmin(Guid adminId)
        {
            var admin = adminRepository.GetAdminById(adminId);

            if (admin == null)
            {
                return NotFound("Admin not found.");
            }
            return Ok(mapper.Map<AdminDto>(admin));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("search")]
        [Authorize(Roles = "Admin")]
        public IActionResult Search(String? firstName, String? lastName, String? state, String? city, String? street, String? postalCode, String? email, String? phone)
        {
            var admins = adminRepository.FindAdmins(firstName, lastName, state, city, street, postalCode, email, phone);
            if (admins == null || !admins.Any())
            {
                return NotFound("Admin not found.");
            }

            return Ok(admins);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Authorize(Roles = "Admin")]
        public ActionResult<AdminConfirmationDto> CreateAdmin([FromBody] AdminCreationDto admin)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState); // Vraćajte 400 Bad Request za validacione greške
                }

                string passwordHash = BCrypt.Net.BCrypt.HashPassword(admin.Password);
                admin.Password = passwordHash;

                Admin mappedAdmin = mapper.Map<Admin>(admin);
                AdminConfirmation confirmationAdmin = adminRepository.CreateAdmin(mappedAdmin);
                adminRepository.SaveChanges();


                return Ok(confirmationAdmin);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Create Error");
            }


            //try
            //{
            //    var admin1 = context.HashPassword(admin.Password);
            //    var salt = context.HashPassword(admin.Salt);
            //    Admin adminEntity = mapper.Map<Admin>(admin);
            //    adminEntity.Password = admin1.Item1;
            //    adminEntity.Salt = salt.Item2;
            //    //String HashPassword = admin1.Item1;
            //    //String HashSalt = admin1.Item2;
            //    //admin.Password = HashPassword;
            //    AdminConfirmation confirmation = adminRepository.CreateAdmin(adminEntity);
            //    adminRepository.SaveChanges();

            //    string location = linkGenerator.GetPathByAction("GetAdmin", "Admin", new { adminId = confirmation.AdminId });

            //    return Created(location, mapper.Map<AdminConfirmationDto>(confirmation));
            //}

            //catch (Exception ex)
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, "Create error" + ex.ToString());
            //}
        }

        [HttpPut]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Admin")]
        public ActionResult<AdminDto> UpdateAdmin(AdminUpdateDto admin)
        {
            try
            {
                var oldAdmin = adminRepository.GetAdminById(admin.AdminId);
                if (oldAdmin == null)
                {
                    return NotFound();
                }
                Admin adminEntity = mapper.Map<Admin>(admin);
                mapper.Map(adminEntity, oldAdmin);
                adminRepository.SaveChanges();
                return Ok(mapper.Map<AdminDto>(oldAdmin));
            }

            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{adminId}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteAdmin(Guid adminId)
        {
            try
            {
                var admin = adminRepository.GetAdminById(adminId);

                if (admin == null)
                {
                    return NotFound();
                }

                adminRepository.DeleteAdmin(adminId);
                adminRepository.SaveChanges();
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Delete error");
            }
        }

        [HttpOptions]
        [AllowAnonymous]
        public IActionResult GetAdminOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }



    }
}
