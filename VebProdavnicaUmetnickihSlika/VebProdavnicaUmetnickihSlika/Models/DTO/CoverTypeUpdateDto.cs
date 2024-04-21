using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class CoverTypeUpdateDto
    {
        public Guid CoverTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
