using VebProdavnicaUmetnickihSlika.Models;

namespace VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class AdminConfirmationDto
    {
        public Guid AdminId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        //public User TypeOfUser { get; set; }
        public RoleEnum Role { get; set; }
    }
}
