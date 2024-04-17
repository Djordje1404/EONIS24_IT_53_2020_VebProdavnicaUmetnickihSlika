using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class AdminRepository : Repository<Admin>, IAdminRepository
    {
        private ApplicationDBContext _dbContext;

        public AdminRepository(ApplicationDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        //commit test

        public void Update(Admin obj)
        {
            _dbContext.Admins.Update(obj);
        }
    }
}
