using VebProdavnicaUmetnickihSlika.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class OrderDetailUpdateDto
    {
        public Guid OrderDetailId { get; set; }

        public Guid? OrderId { get; set; }

        public Guid? ProductId { get; set; }

        public int? Quantity { get; set; }
        //public decimal Price { get; set; }
    }
}
