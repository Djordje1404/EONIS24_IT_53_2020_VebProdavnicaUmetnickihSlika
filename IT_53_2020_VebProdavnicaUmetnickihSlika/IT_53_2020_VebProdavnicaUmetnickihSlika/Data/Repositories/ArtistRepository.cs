using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class ArtistRepository : Repository<Artist>, IArtistRepository
    {
        private ApplicationDBContext _dbContext;

        public ArtistRepository(ApplicationDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public void Update(Artist obj)
        {
            _dbContext.Artists.Update(obj);
        }
    }
}
