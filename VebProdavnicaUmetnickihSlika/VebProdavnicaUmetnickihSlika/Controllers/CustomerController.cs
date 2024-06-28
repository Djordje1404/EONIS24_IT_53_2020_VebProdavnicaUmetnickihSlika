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
using VebProdavnicaUmetnickihSlika.Data;

namespace VebProdavnicaUmetnickihSlika.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json", "application/xml")]
    //[Authorize(Roles = "Admin")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository customerRepository;
        private readonly IAdminRepository adminRepository;
        private readonly LinkGenerator linkGenerator;
        private readonly IMapper mapper;
        private readonly SieveProcessor sieveProcessor;
        private readonly ApplicationDBContext context;
        private readonly UserService _userService;
        //private readonly IService service;

        public CustomerController(ICustomerRepository customerRepository, IAdminRepository adminRepository, LinkGenerator linkGenerator, IMapper mapper, SieveProcessor sieveProcessor, UserService userService)
        {
            this.customerRepository = customerRepository;
            this.adminRepository = adminRepository;
            this.linkGenerator = linkGenerator;
            this.mapper = mapper;
            this.sieveProcessor = sieveProcessor;
            this._userService = userService;
            //service;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        //[Authorize(Roles = "Admin")]
        public ActionResult<List<CustomerDto>> GetCustomers([FromQuery] SieveModel model)
        {
            var customers = customerRepository.GetCustomers();

            if (customers == null)
            {
                return NoContent();
            }

            customers = sieveProcessor.Apply<Customer>(model, customers.AsQueryable()).ToList();
            return Ok(mapper.Map<List<CustomerDto>>(customers));


        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{customerId}")]
        //[Authorize(Roles = "Admin")]
        public ActionResult<CustomerDto> GetCustomer(Guid customerId)
        {
            var customer = customerRepository.GetCustomerById(customerId);

            if (customer == null)
            {
                return NotFound("Customer not found.");
            }
            return Ok(mapper.Map<CustomerDto>(customer));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("search")]
        [Authorize(Roles = "Admin")]
        public IActionResult Search(String? firstName, String? lastName, String? state, String? city, String? street, String? postalCode, String? email, String? phone)
        {
            var customers = customerRepository.FindCustomers(firstName, lastName, state, city, street, postalCode, email, phone);
            if (customers == null || !customers.Any())
            {
                return NotFound("Customer not found.");
            }

            return Ok(customers);
        }

        [HttpGet("username-exists")]
        public async Task<ActionResult<bool>> UserNameExists(string userName)
        {
            var exists = await _userService.UserNameExistsAsync(userName);
            return Ok(exists);
        }

        [HttpGet("email-exists")]
        public async Task<ActionResult<bool>> EmailExists(string email)
        {
            var exists = await _userService.EmailExistsAsync(email);
            return Ok(exists);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CustomerConfirmationDto>> CreateCustomer([FromBody] CustomerCreationDto customer)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState); // Vraćajte 400 Bad Request za validacione greške
                }

                if (await _userService.UserNameExistsAsync(customer.UserName))
                {
                    return BadRequest(new { message = "Username already exists. Please choose another one." });
                }

                if (await _userService.EmailExistsAsync(customer.Email))
                {
                    return BadRequest(new { message = "Email already exists. Please choose another one." });
                }

                string passwordHash = BCrypt.Net.BCrypt.HashPassword(customer.Password);
                customer.Password = passwordHash;

                Customer mappedCustomer = mapper.Map<Customer>(customer);
                CustomerConfirmation confirmationCustomer = customerRepository.CreateCustomer(mappedCustomer);
                customerRepository.SaveChanges();

                return Ok(confirmationCustomer);
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Error during customer creation: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Create Error");
            }
        }

        [HttpPut]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<CustomerDto>> UpdateCustomer(CustomerUpdateDto customer)
        {
            try
            {
                var oldCustomer = customerRepository.GetCustomerById(customer.CustomerId);
                if (oldCustomer == null)
                {
                    return NotFound();
                }

                if (await _userService.UserNameExistsAsync(customer.UserName) && oldCustomer.UserName != customer.UserName)
                {
                    return BadRequest(new { message = "Username already exists. Please choose another one." });
                }

                if (await _userService.EmailExistsAsync(customer.Email) && oldCustomer.Email != customer.Email)
                {
                    return BadRequest(new { message = "Email already exists. Please choose another one." });
                }

                Customer customerEntity = mapper.Map<Customer>(customer);

                // Kriptovanje password-a ako je unesen novi password
                if (!string.IsNullOrEmpty(customer.Password))
                {
                    string passwordHash = BCrypt.Net.BCrypt.HashPassword(customer.Password);
                    customerEntity.Password = passwordHash;
                }
                else
                {
                    // Ako password nije unesen, zadržite stari password
                    customerEntity.Password = oldCustomer.Password;
                }

                mapper.Map(customerEntity, oldCustomer);
                customerRepository.SaveChanges();
                return Ok(mapper.Map<CustomerDto>(oldCustomer));
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }


        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{customerId}")]
        [Authorize(Roles = "Admin,Customer")]
        public IActionResult DeleteCustomer(Guid customerId)
        {
            try
            {
                var customer = customerRepository.GetCustomerById(customerId);

                if (customer == null)
                {
                    return NotFound();
                }



                customerRepository.DeleteCustomer(customerId);
                customerRepository.SaveChanges();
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
