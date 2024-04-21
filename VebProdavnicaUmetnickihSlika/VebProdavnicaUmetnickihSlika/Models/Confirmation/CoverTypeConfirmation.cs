using VebProdavnicaUmetnickihSlika.Models;
using System.ComponentModel.DataAnnotations;

namespace VebProdavnicaUmetnickihSlika.Models.Confirmation
{
    public class CoverTypeConfirmation
    {
        public Guid CoverTypeId { get; set; }
        public string Name { get; set; }
    }
}
 