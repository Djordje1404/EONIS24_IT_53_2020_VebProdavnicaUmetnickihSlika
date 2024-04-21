using Sieve.Attributes;
using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class CoverType
    {
        [Key]
        public Guid CoverTypeId { get; set; }
        [Display(Name = "Cover Type")]
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string Name { get; set;}
        public string Description { get; set;}
    }
}
