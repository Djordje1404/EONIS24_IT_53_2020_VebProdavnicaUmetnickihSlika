using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }

        [Required]
        [Display(Name = "List Price")]
        public double ListPrice { get; set; }

        [Required]
        [Display(Name = "Price for 1-5")]
        public double Price { get; set; }

        [Required]
        [Display(Name = "Price for 6-10")]
        public double Price5 { get; set; }

        [Required]
        [Display(Name = "Price for 10+")]
        public double Price10 { get; set; }

        public string Technique { get; set; }

        //[Required]
        public int ArtPeriodId { get; set; }
        [ForeignKey("ArtPeriodId")]
        public ArtPeriod? ArtPeriod { get; set; }

        //[Required]
        public int CoverTypeId { get; set; }
        [ForeignKey("CoverTypeId")]
        public CoverType? CoverType { get; set; }

        //[Required]
        public int ArtistId { get; set; }
        [ForeignKey("ArtistId")]
        public Artist? Artist { get; set;}

    }
}
