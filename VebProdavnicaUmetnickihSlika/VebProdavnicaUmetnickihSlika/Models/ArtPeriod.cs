using Sieve.Attributes;
using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class ArtPeriod
    {
        [Key]
        public Guid ArtPeriodId { get; set; }
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string ArtPeriodName { get; set;}
        [Sieve(CanFilter = true, CanSort = true)] public DateTime? StartDate { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public DateTime? EndDate { get; set; }
    }
}
