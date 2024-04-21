using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class ArtPeriod
    {
        [Key]
        public Guid ArtPeriodId { get; set; }
        [Required]
        public string ArtPeriodName { get; set;}
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
