namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class ProductConfirmationDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public int QuantityOnStock { get; set; }
    }
}
