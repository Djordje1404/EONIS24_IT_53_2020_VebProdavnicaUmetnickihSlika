using System.ComponentModel.DataAnnotations;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Models
{
    public class Artist
    {
        [Key]
        public int ArtistId { get; set; }
        [Required]
        public string ArtistFirstName { get; set; }
        [Required]
        public string ArtistLastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
