using System.ComponentModel.DataAnnotations;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Models
{
    public class CoverType
    {
        [Key]
        public int CoverTypeId { get; set; }
        [Display(Name = "Cover Type")]
        [Required]
        public string Name { get; set;}
        public string Description { get; set;}
    }
}
