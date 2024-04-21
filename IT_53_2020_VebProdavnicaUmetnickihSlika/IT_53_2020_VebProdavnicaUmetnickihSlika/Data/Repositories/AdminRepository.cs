using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using Microsoft.EntityFrameworkCore;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class AdminRepository : Repository<Admin>, IAdminRepository
    {
        private ApplicationDBContext _dbContext;

        public AdminRepository(ApplicationDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Admin> GetAdmins()
        {
            return _dbContext.Admins.ToList();
        }

        //commit test

        public void Update(Admin obj)
        {
            _dbContext.Admins.Update(obj);
        }
    }
}
