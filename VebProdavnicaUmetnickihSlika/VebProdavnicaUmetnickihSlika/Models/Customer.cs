using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sieve.Attributes;
using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models
{
    [Index(nameof(UserName), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class Customer : IUser
    {
        [Key]
        public Guid CustomerId { get; set; }
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string FirstName { get; set; }
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string LastName { get; set; }
        public string UserName { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public string? State { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public string? City { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public string? StreetAddress { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public string? PostalCode { get; set; }
        //public User TypeOfUser { get; set; }
        [EnumDataType(typeof(RoleEnum))]
        public RoleEnum? Role { get; set; }
        public string? Email { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public string? PhoneNumber { get; set; }
        public string? Password { get; set; }
        public string? Salt { get; set; }
    }

}
