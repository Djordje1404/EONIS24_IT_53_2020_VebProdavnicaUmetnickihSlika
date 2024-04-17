using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/customers")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    [Authorize(Roles = SD.Role_Admin)]
    public class CustomerController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LinkGenerator _linkGenerator;
        private readonly IMapper mapper;

        public CustomerController(IUnitOfWork unitOfWork, LinkGenerator linkGenerator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _linkGenerator = linkGenerator;
            this.mapper = mapper;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<Customer>> GetCustomers()
        {
            var customers = _unitOfWork.Customer.GetAll();
            if (customers == null)
            {
                return NoContent();
            }
            return Ok(customers);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{CustomerId}")]
        public ActionResult<Customer> GetCustomer(Guid Id)
        {
            var customer = _unitOfWork.Customer.GetById(Id);
            if (customer == null)
            {
                return NoContent();
            }

            return Ok(customer);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<Customer> CreateCustomer([FromBody] Customer customer)
        {
            try
            {
                _unitOfWork.Customer.Create(customer);
                _unitOfWork.Save();

                string location = _linkGenerator.GetPathByAction("GetCustomer", "Customer", new { Id = customer.Id });

                return Created(location, customer);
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
        public ActionResult<Customer> UpdateCustomer(Customer customer)
        {
            try
            {
                var oldCustomer = _unitOfWork.Customer.GetById(customer.Id);
                if (oldCustomer == null)
                {
                    return NotFound();
                }
                Customer customerEntity = mapper.Map<Customer>(customer);
                mapper.Map(customerEntity, oldCustomer);
                _unitOfWork.Save();
                return Ok(oldCustomer);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{CustomerId}")]
        public IActionResult DeleteCustomer(string? id)//string, int, guid??
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("Customer ID cannot be null.");
                }

                var customer = _unitOfWork.Customer.GetFirstOrDefault(u => u.Id == id);
                if (customer == null)
                {
                    return NotFound();
                }

                _unitOfWork.Customer.Delete(customer);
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
        public IActionResult GetCustomerOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }

    }
}
