using VebProdavnicaUmetnickihSlika.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class ProductUpdateDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public decimal ListPrice { get; set; }

        public decimal Price { get; set; }

        public decimal Price5 { get; set; }
        public decimal Price10 { get; set; }

        public string Technique { get; set; }
        public int QuantityOnStock { get; set; }
        public string ImageUrl { get; set; }
        public Guid? ArtPeriodId { get; set; }
        public Guid? CoverTypeId { get; set; }
        public Guid? ArtistId { get; set; }
    }
}
