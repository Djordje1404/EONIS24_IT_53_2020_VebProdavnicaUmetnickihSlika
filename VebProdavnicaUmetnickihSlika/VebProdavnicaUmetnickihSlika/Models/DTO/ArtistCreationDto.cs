using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class ArtistCreationDto
    {
        
        public string ArtistFirstName { get; set; }
        public string ArtistLastName { get; set; }
        [DataType(DataType.Date, ErrorMessage = "Please enter the correct date format.")]
        public DateTime? DateOfBirth { get; set; }
        public string Desc { get; set; }
        public string ImageUrl { get; set; }
    }
}
