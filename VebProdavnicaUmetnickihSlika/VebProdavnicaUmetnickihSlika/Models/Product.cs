using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class Product
    {
        [Key]
        public Guid ProductId { get; set; }
        [Required]
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }

        [Required]
        [Display(Name = "List Price")]
        public decimal ListPrice { get; set; }

        [Required]
        [Display(Name = "Price for 1-5")]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Price for 6-10")]
        public decimal Price5 { get; set; }

        [Required]
        [Display(Name = "Price for 10+")]
        public decimal Price10 { get; set; }

        public string Technique { get; set; }
        public int QuantityOnStock { get; set; } 

        [Required]
        public Guid ArtPeriodId { get; set; }
        [ForeignKey("ArtPeriodId")]
        public ArtPeriod? ArtPeriod { get; set; }

        [Required]
        public Guid CoverTypeId { get; set; }
        [ForeignKey("CoverTypeId")]
        public CoverType? CoverType { get; set; }

        [Required]
        public Guid ArtistId { get; set; }
        [ForeignKey("ArtistId")]
        public Artist? Artist { get; set;}

    }
}
