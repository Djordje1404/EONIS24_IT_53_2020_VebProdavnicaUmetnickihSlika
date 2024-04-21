using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class ArtistCreationDto
    {
        
        public string ArtistFirstName { get; set; }
        public string ArtistLastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
