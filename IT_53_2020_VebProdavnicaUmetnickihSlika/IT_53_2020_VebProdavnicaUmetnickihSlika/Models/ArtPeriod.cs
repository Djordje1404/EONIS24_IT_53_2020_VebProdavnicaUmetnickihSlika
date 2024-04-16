using System.ComponentModel.DataAnnotations;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Models
{
    public class ArtPeriod
    {
        [Key]
        public int ArtPeriodId { get; set; }
        [Required]
        public string ArtPeriodName { get; set;}
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
