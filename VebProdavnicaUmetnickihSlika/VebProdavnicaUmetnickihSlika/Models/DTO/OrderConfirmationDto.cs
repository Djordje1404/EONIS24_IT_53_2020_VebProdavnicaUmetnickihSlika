namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class OrderConfirmationDto
    {
        public Guid OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime ShippingDate { get; set; }
        public decimal OrderTotal { get; set; }
        public OrderStatusEnum? OrderStatus { get; set; }
        public Guid OrderDetailId { get; set; }
        public int Quantity { get; set; }

        
    }
}
