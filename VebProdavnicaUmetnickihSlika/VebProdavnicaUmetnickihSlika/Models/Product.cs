using Sieve.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class Product
    {
        [Key]
        public Guid ProductId { get; set; }
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string ProductName { get; set; }
        public string Description { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public string Code { get; set; }

        [Required]
        [Display(Name = "List Price")]
        [Sieve(CanFilter = true, CanSort = true)] public decimal ListPrice { get; set; }

        [Required]
        [Display(Name = "Price for 1-5")]
        [Sieve(CanFilter = true, CanSort = true)] public decimal Price { get; set; }

        [Required]
        [Display(Name = "Price for 6-10")]
        [Sieve(CanFilter = true, CanSort = true)] public decimal Price5 { get; set; }

        [Required]
        [Display(Name = "Price for 10+")]
        [Sieve(CanFilter = true, CanSort = true)] public decimal Price10 { get; set; }

        [Sieve(CanFilter = true, CanSort = true)] public string Technique { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public int QuantityOnStock { get; set; }
        public string ImageUrl { get; set; }

        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public Guid ArtPeriodId { get; set; }
        [ForeignKey("ArtPeriodId")]
        public ArtPeriod? ArtPeriod { get; set; }

        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public Guid CoverTypeId { get; set; }
        [ForeignKey("CoverTypeId")]
        public CoverType? CoverType { get; set; }

        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public Guid ArtistId { get; set; }
        [ForeignKey("ArtistId")]
        public Artist? Artist { get; set; }

    }
}
