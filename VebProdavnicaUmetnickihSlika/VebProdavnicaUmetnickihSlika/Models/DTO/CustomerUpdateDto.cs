using VebProdavnicaUmetnickihSlika.Models;
using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class CustomerUpdateDto
    {
        public Guid CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? StreetAddress { get; set; }
        public string? PostalCode { get; set; }
        //public User TypeOfUser { get; set; }
        public RoleEnum Role { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Password { get; set; }
        public string? Salt { get; set; }
    }
}
