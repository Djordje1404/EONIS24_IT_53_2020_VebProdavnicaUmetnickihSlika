using Sieve.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class OrderHeader
    {
        [Key]
        public Guid OrderId { get; set; }

        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public Guid? AdminId { get; set; }
        [ForeignKey("AdminId")]
        public Admin? Admin { get; set; }

        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public Guid CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public DateTime OrderDate { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public DateTime ShippingDate { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public decimal OrderTotal { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public OrderStatusEnum? OrderStatus { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public PaymentMethodEnum? PaymentMethod { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public PaymentStatusEnum? PaymentStatus { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public DateTime PaymentDate { get; set; }
        public string? PaymentIntentId { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public string? TrackingNumber { get; set; }
        [Sieve(CanFilter = true, CanSort = true)] public string? Carrier { get; set; }

        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string PhoneNumber { get; set; }
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string StreetAddress { get; set; }
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string City { get; set; }
        [Required]
        [Sieve(CanFilter = true, CanSort = true)] public string State { get; set; }

        [Sieve(CanFilter = true, CanSort = true)] public string PostalCode { get; set; }

        //public List<OrderDetail>? OrderDetails { get; set; }

    }
}
