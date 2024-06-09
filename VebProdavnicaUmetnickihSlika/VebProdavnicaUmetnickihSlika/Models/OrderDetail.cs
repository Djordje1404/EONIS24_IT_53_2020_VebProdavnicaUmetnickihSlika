using Sieve.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class OrderDetail
    {
        [Key]
        public Guid? OrderDetailId { get; set; }
        
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public Guid? OrderId { get; set; }
        [ForeignKey("OrderId")]
        public OrderHeader? Order { get; set; }

        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public Guid? ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        [Sieve(CanFilter = true, CanSort = true)] public int Quantity { get; set; }



    }
}
