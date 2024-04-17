using System.ComponentModel.DataAnnotations;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class EmployeeDTO
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? StreetAddress { get; set; }
        public string? PostalCode { get; set; }
        public User TypeOfUser { get; set; }
    }
}
