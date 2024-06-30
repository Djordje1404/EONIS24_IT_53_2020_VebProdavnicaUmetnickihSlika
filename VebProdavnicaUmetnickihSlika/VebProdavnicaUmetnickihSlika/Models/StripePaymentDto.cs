using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class StripePaymentDto
    {
        public int Amount { get; set; }
        public string Token { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; }
        public string PhoneNumber { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string CustomerId { get; set; }
        public string PaymentIntentId { get; set; }
    }


}
