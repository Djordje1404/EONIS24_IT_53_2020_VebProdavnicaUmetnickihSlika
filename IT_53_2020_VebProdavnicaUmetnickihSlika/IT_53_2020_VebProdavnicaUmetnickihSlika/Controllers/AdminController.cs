using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/admins")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    //[Authorize(Roles = SD.Role_Admin)]
    public class AdminController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LinkGenerator _linkGenerator;
        private readonly IMapper mapper;

        public AdminController(IUnitOfWork unitOfWork, LinkGenerator linkGenerator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _linkGenerator = linkGenerator;
            this.mapper = mapper;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<Admin>> GetAdmins()
        {
            var admins = _unitOfWork.Admin.GetAll();
            if (admins == null)
            {
                return NoContent();
            }
            return Ok(admins);
        }
        //public ActionResult<List<Admin>> GetAdmins()
        //{
        //    var admins = _unitOfWork.Admin.GetAdmins();
        //    if (admins == null)
        //    {
        //        return NoContent();
        //    }
        //    return Ok(admins);
        //}

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{Id}")]
        public ActionResult<Admin> GetAdmin(Guid Id)
        {
            var admin = _unitOfWork.Admin.GetById(Id);
            if (admin == null)
            {
                return NoContent();
            }

            return Ok(admin);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<Admin> CreateAdmin([FromBody] Admin admin)
        {
            try
            {
                _unitOfWork.Admin.Create(admin);
                _unitOfWork.Save();

                string location = _linkGenerator.GetPathByAction("GetAdmin", "Admin", new { Id = admin.Id });

                return Created(location, admin);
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
        public ActionResult<Admin> UpdateAdmin(Admin admin)
        {
            try
            {
                var oldAdmin = _unitOfWork.Admin.GetById(admin.Id);
                if (oldAdmin == null)
                {
                    return NotFound();
                }
                Admin adminEntity = mapper.Map<Admin>(admin);
                mapper.Map(adminEntity, oldAdmin);
                _unitOfWork.Save();
                return Ok(oldAdmin);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError) ]
        [HttpDelete("{AdminId}")]
        public IActionResult DeleteAdmin(string? id)//string, int, guid??
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("Admin ID cannot be null.");
                }

                var admin = _unitOfWork.Admin.GetFirstOrDefault(u => u.Id == id);
                if (admin == null)
                {
                    return NotFound();
                }

                _unitOfWork.Admin.Delete(admin);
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
        public IActionResult GetAdminOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }

    }
}
