//using VebProdavnicaUmetnickihSlika.Data;
//using VebProdavnicaUmetnickihSlika.Models;
//using Microsoft.Extensions.Configuration;
//using Microsoft.IdentityModel.Tokens;
//using System;
//using System.IdentityModel.Tokens.Jwt;
//using System.Text;
//using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
//using VebProdavnicaUmetnickihSlika.Helpers;

//namespace ExamRegistrationService.Helpers
//{
//    public class AuthenticationHelper : IAuthenticationHelper
//    {
//        private readonly IConfiguration configuration;
//        private readonly IAdminRepository adminRepository;
//        private readonly ICustomerRepository customerRepository;

//        public AuthenticationHelper(IConfiguration configuration, IAdminRepository adminRepository, ICustomerRepository customerRepository)
//        {
//            this.configuration = configuration;
//            this.adminRepository = adminRepository;
//            this.customerRepository = customerRepository;
//        }

//        /// <summary>
//        /// Vrši autentifikaciju principala
//        /// </summary>
//        /// <param name="principal">Principal za autentifikaciju</param>
//        /// <returns></returns>
//        public bool AuthenticatePrincipal(Principal principal)
//        {
//            if ((adminRepository.AdminWithCredentialsExists(principal.Username, principal.Password)) ||
//                (customerRepository.CustomerWithCredentialsExists(principal.Username, principal.Password)))
//            {
//                return true;
//            }

//            return false;
//        }

//        /// <summary>
//        /// Generiše novi token za autentifikovanog principala
//        /// </summary>
//        /// <param name="principal">Autentifikovani principal</param>
//        /// <returns></returns>
//        public string GenerateJwt(Principal principal)
//        {
//            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
//            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

//            var token = new JwtSecurityToken(configuration["Jwt:Issuer"],
//                                             configuration["Jwt:Issuer"],
//                                             null,
//                                             expires: DateTime.Now.AddMinutes(120),
//                                             signingCredentials: credentials);

//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }
//    }
//}
