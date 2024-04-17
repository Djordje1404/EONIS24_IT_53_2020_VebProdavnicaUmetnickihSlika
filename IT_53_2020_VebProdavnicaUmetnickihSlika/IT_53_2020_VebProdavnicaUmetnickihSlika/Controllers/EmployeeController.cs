using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/employees")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    [Authorize(Roles = SD.Role_Admin)]
    public class EmployeeController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LinkGenerator _linkGenerator;
        private readonly IMapper mapper;

        public EmployeeController(IUnitOfWork unitOfWork, LinkGenerator linkGenerator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _linkGenerator = linkGenerator;
            this.mapper = mapper;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<Employee>> GetEmployees()
        {
            var employees = _unitOfWork.Employee.GetAll();
            if (employees == null)
            {
                return NoContent();
            }
            return Ok(employees);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{EmployeeId}")]
        public ActionResult<Employee> GetEmployee(Guid Id)
        {
            var employee = _unitOfWork.Employee.GetById(Id);
            if (employee == null)
            {
                return NoContent();
            }

            return Ok(employee);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<Employee> CreateEmployee([FromBody] Employee employee)
        {
            try
            {
                _unitOfWork.Employee.Create(employee);
                _unitOfWork.Save();

                string location = _linkGenerator.GetPathByAction("GetEmployee", "Employee", new { Id = employee.Id });

                return Created(location, employee);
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
        public ActionResult<Employee> UpdateEmployee(Employee employee)
        {
            try
            {
                var oldEmployee = _unitOfWork.Employee.GetById(employee.Id);
                if (oldEmployee == null)
                {
                    return NotFound();
                }
                Employee employeeEntity = mapper.Map<Employee>(employee);
                mapper.Map(employeeEntity, oldEmployee);
                _unitOfWork.Save();
                return Ok(oldEmployee);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{EmployeeId}")]
        public IActionResult DeleteEmployee(string? id)//string, int, guid??
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("Employee ID cannot be null.");
                }

                var employee = _unitOfWork.Employee.GetFirstOrDefault(u => u.Id == id);
                if (employee == null)
                {
                    return NotFound();
                }

                _unitOfWork.Employee.Delete(employee);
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
        public IActionResult GetEmployeeOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }

    
}
}
