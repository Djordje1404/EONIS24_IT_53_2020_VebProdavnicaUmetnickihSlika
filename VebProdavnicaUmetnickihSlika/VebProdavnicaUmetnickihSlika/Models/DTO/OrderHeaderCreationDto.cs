using VebProdavnicaUmetnickihSlika.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class OrderHeaderCreationDto
    {

        public Guid? AdminId { get; set; }
        public Guid? CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime ShippingDate { get; set; }
        public decimal OrderTotal { get; set; }
        public OrderStatusEnum? OrderStatus { get; set; }
        public PaymentMethodEnum? PaymentMethod { get; set; }
        public PaymentStatusEnum? PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? TrackingNumber { get; set; }
        public string? Carrier { get; set; }

        public string PhoneNumber { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string? PaymentIntentId { get; set; }
    }
}
