namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Models.DTO
{
    public class AdminConfirmationDTO
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public User TypeOfUser { get; set; }
    }
}
