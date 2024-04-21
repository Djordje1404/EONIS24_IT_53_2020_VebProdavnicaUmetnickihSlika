using VebProdavnicaUmetnickihSlika.Models;

namespace VebProdavnicaUmetnickihSlika.Models.Confirmation
{
    public class CustomerConfirmation
    {
        public Guid CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }

        //public User TypeOfUser { get; set; }
        public RoleEnum Role { get; set; }
    }
}
