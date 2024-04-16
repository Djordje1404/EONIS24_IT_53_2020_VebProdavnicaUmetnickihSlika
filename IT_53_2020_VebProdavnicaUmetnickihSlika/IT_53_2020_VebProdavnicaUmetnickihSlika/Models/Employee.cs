using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Models
{
    public class Employee : IdentityUser
    {
        //[Key]
        //public Guid EmployeeId { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? StreetAddress { get; set; }
        public string? PostalCode { get; set; }
        public User TypeOfUser { get; set; }
        //public string? Email {  get; set; }
        //public string? PhoneNumber {  get; set; }

    }
}
