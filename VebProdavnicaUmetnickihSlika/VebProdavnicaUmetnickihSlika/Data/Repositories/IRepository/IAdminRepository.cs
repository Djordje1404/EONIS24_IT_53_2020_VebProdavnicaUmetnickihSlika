using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IAdminRepository
    {
        List<Admin> GetAdmins();

        Admin GetAdminById(Guid adminId);

        AdminConfirmation CreateAdmin(Admin admin);

        void UpdateAdmin(Admin admin);

        void DeleteAdmin(Guid adminId);

        bool SaveChanges();
        public Admin GetAdminByUserName(string userName);
        //public bool AdminWithCredentialsExists(string username, string password);
        public Admin GetAdminByUsernameAndPassword(string username, string password);

        IEnumerable<Admin> FindAdmins(String? firstName, String? lastName, String? state, String? city, String? street, String? postalCode, String? email, String? phone);

    }
}
