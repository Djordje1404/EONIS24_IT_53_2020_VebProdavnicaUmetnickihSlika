using Sieve.Attributes;
using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class Artist
    {
        [Key]
        public Guid ArtistId { get; set; }
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string ArtistFirstName { get; set; }
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string ArtistLastName { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public DateTime? DateOfBirth { get; set; }
        public string Desc {  get; set; }
        public string ImageUrl {  get; set; }
    }
}
