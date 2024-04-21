using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IAdminRepository : IRepository<Admin>
    {
        void Update(Admin obj);
        List<Admin> GetAdmins();
    }
}
