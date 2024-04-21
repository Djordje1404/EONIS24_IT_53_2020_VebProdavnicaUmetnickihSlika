namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class OrderHeaderConfirmationDto
    {
        public Guid OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime ShippingDate { get; set; }
        public decimal OrderTotal { get; set; }
        public OrderStatusEnum? OrderStatus { get; set; }
    }
}
