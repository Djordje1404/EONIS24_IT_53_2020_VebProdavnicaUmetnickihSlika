using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class ArtPeriodUpdateDto
    {
        public Guid ArtPeriodId { get; set; }
        public string ArtPeriodName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
