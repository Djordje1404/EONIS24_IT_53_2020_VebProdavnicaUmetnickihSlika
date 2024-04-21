using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IArtPeriodRepository : IRepository<ArtPeriod>
    {
        void Update(ArtPeriod obj);
    }
}
