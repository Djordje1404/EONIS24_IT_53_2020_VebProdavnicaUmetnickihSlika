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

        public AuthController(IAdminRepository adminRepository, ICustomerRepository customerRepository, IConfiguration _configuration, ApplicationDBContext context)
        {
            this.adminRepository = adminRepository;
            this._configuration = _configuration;
            this.customerRepository = customerRepository;
            this.context = context;
        }


        [HttpGet("user/{username}")]
        public async Task<IActionResult> GetUserByUsername(string username)
        {
            var user = await context.Customers.FirstOrDefaultAsync(c => c.UserName == username);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                user.CustomerId,
                user.FirstName,
                user.LastName,
                user.Email,
                user.StreetAddress,
                user.City,
                user.State,
                user.PostalCode,
                user.PhoneNumber
            });
        }

        [HttpPost("login")]
        public ActionResult<Admin> Login(LoginDto request)
        {
            /* if(korisnik.username != request.username)
             {
                 return BadRequest("Korisnik not found.");
             }

             if(!BCrypt.Net.BCrypt.Verify(request.passwordHash, korisnik.pasword))
             {
                 return BadRequest("Wrong name");
             }*/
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

        [HttpPost("register")]
        public ActionResult Register(RegisterDto request)
        {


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

        private string CreateTokenCustomer(Customer customer)
        {
            List<Claim> claims = new List<Claim> {
                new Claim(ClaimTypes.Name, customer.UserName),
                new Claim(ClaimTypes.Role, customer.Role.ToString()),
              //  new Claim(ClaimTypes.Role, "User") "Admin"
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
              //  new Claim(ClaimTypes.Role, "User") "Admin"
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
