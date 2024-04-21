using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class OrderHeader
    {
        [Key]
        public Guid OrderId { get; set; }

        [Required]
        public Guid AdminId { get; set; }
        [ForeignKey("AdminId")]
        public Admin? Admin { get; set; }

        [Required]
        public Guid CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }
        public DateTime ShippingDate { get; set; }
        public decimal OrderTotal { get; set; }
        public OrderStatusEnum? OrderStatus { get; set; }
        public PaymentMethodEnum? PaymentMethod { get; set; }
        public PaymentStatusEnum? PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? TrackingNumber { get; set; }
        public string? Carrier { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string StreetAddress { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string State { get; set; }

        //public List<OrderDetail>? OrderDetails { get; set; }

    }
}
