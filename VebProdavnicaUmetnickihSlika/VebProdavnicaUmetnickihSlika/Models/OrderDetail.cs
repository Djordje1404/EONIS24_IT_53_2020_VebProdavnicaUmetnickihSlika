using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class OrderDetail
    {
        [Key]
        public Guid OrderDetailId { get; set; }
        
        [Required]
        public Guid OrderId { get; set; }
        [ForeignKey("OrderId")]
        public OrderHeader? Order { get; set; }

        [Required]
        public Guid? ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
        
        public int Quantity { get; set; }



    }
}
