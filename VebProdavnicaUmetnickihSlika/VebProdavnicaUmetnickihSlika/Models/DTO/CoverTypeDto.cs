using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class CoverTypeDto
    {
        public Guid CoverTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
