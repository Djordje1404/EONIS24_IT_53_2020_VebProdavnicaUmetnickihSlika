using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class ArtistUpdateDto
    {
        public Guid ArtistId { get; set; }
        public string ArtistFirstName { get; set; }
        public string ArtistLastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Desc { get; set; }
        public string ImageUrl { get; set; }
    }
}
