using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Models
{
    public class OrderHeader
    {
        [Key]
        public int OrderId { get; set; }

        //[Required]
        //public string EmployeeId { get; set; }
        //[ForeignKey("EmployeeId")]
        //public Employee? Employee { get; set; }

        ////[Required]
        //public string CustomerId {  get; set; }
        //[ForeignKey("CustomerId")]
        //public Customer? Customer { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }
        public DateTime ShippingDate { get; set; }
        public double OrderTotal { get; set; }
        public string? OrderStatus { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? TrackingNumber { get; set; }
        public string? Carrier { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string StreetAddress { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string State { get; set; }

    }
}
