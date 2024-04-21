using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }
        
        //[Required]
        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public OrderHeader Order { get; set; }

        //[Required]
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
        
        public int Quantity { get; set; }
        public double Price { get; set; }



    }
}
