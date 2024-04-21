using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class Artist
    {
        [Key]
        public Guid ArtistId { get; set; }
        [Required]
        public string ArtistFirstName { get; set; }
        [Required]
        public string ArtistLastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
