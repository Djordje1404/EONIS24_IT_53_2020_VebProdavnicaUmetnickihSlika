using VebProdavnicaUmetnickihSlika.Models;

namespace VebProdavnicaUmetnickihSlika.Models.Confirmation
{
    public class OrderDetailConfirmation
    {
        public Guid OrderDetailId { get; set; }
        public int Quantity { get; set; }
    }
}
