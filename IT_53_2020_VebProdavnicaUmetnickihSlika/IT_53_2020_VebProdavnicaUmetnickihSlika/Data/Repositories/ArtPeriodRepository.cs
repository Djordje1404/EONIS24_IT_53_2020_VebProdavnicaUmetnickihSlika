using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class ArtPeriodRepository : Repository<ArtPeriod>, IArtPeriodRepository
    {
        private ApplicationDBContext _dbContext;

        public ArtPeriodRepository(ApplicationDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public void Update(ArtPeriod obj)
        {
            _dbContext.ArtPeriods.Update(obj);
        }
    }
}
