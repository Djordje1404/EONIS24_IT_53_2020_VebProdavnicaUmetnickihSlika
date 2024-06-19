using VebProdavnicaUmetnickihSlika.Data;
using VebProdavnicaUmetnickihSlika.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using VebProdavnicaUmetnickihSlika.Data.Repositories;

namespace VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private IAdminRepository adminRepository;
        private ICustomerRepository customerRepository;
        private readonly IConfiguration _configuration;
        private readonly ApplicationDBContext context;
        private readonly UserService _userService;

        public AuthController(UserService userService, IAdminRepository adminRepository, ICustomerRepository customerRepository, IConfiguration _configuration, ApplicationDBContext context)
        {
            this.adminRepository = adminRepository;
            this._configuration = _configuration;
            this.customerRepository = customerRepository;
            this.context = context;
            _userService = userService;

        }

        [HttpGet("user/{username}")]
        public async Task<IActionResult> GetUserByUsername(string username)
        {
            var customer = await context.Customers.FirstOrDefaultAsync(c => c.UserName == username);
            if (customer != null)
            {
                return Ok(new
                {
                    customer.CustomerId,
                    customer.FirstName,
                    customer.LastName,
                    customer.Email,
                    customer.StreetAddress,
                    customer.City,
                    customer.State,
                    customer.PostalCode,
                    customer.PhoneNumber,
                    Role = "Customer"
                });
            }

            var admin = await context.Admins.FirstOrDefaultAsync(a => a.UserName == username);
            if (admin != null)
            {
                return Ok(new
                {
                    admin.AdminId,
                    admin.FirstName,
                    admin.LastName,
                    admin.Email,
                    admin.StreetAddress,
                    admin.City,
                    admin.State,
                    admin.PostalCode,
                    admin.PhoneNumber,
                    Role = "Admin"
                });
            }

            return NotFound();
        }

        [HttpPost("login")]
        public ActionResult<Admin> Login(LoginDto request)
        {
            var username = request.username;
            var password = request.passwordHash;
            Admin admin = adminRepository.GetAdminByUsernameAndPassword(username, password);
            Customer customer = customerRepository.GetCustomerByUsernameAndPassword(username, password);

            if (admin != null)
            {
                string token = CreateToken(admin);
                return Ok(new { token });
            }
            else if (customer != null)
            {
                string token = CreateTokenCustomer(customer);
                return Ok(new { token });
            }

            return NotFound("The user does not exist. Please enter the correct username and password.");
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

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterDto request)
        {
            try
            {
                // Provera da li korisničko ime već postoji
                if (await _userService.UserNameExistsAsync(request.UserName))
                {
                    return BadRequest(new { message = "Username already exists. Please choose another one." });
                }

                if (await _userService.EmailExistsAsync(request.Email))
                {
                    return BadRequest(new { message = "Email already exists. Please choose another one." });
                }

                string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                Customer newCustomer = new Customer
                {
                    CustomerId = Guid.NewGuid(),
                    UserName = request.UserName,
                    Password = passwordHash,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    State = request.State,
                    City = request.City,
                    StreetAddress = request.StreetAddress,
                    PostalCode = request.PostalCode,
                    PhoneNumber = request.PhoneNumber,
                    Role = RoleEnum.Customer
                };

                customerRepository.CreateCustomer(newCustomer);
                customerRepository.SaveChanges();

                return Ok(new { message = "Registration successful." });
            }
            catch (Exception ex)
            {
                // Logujte grešku radi lakšeg debagovanja
                Console.WriteLine($"Error during registration: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred. Please try again later." });
            }
        }


        private string CreateTokenCustomer(Customer customer)
        {
            List<Claim> claims = new List<Claim> {
                new Claim(ClaimTypes.Name, customer.UserName),
                new Claim(ClaimTypes.Role, customer.Role.ToString()),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration.GetSection("AppSettings:Token").Value!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
               );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }

        private string CreateToken(Admin admin)
        {
            List<Claim> claims = new List<Claim> {
                new Claim(ClaimTypes.Name, admin.UserName),
                new Claim(ClaimTypes.Role, admin.Role.ToString()),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration.GetSection("AppSettings:Token").Value!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
               );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }
    }
}
