using VebProdavnicaUmetnickihSlika.Models;

namespace VebProdavnicaUmetnickihSlika.Models.Confirmation
{
    public class ProductConfirmation
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public int QuantityOnStock { get; set; }
        public string ImageUrl { get; set; }
    }
}
