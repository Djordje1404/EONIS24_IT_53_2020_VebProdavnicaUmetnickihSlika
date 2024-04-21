using System.Data;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IArtPeriodRepository
    {
        List<ArtPeriod> GetArtPeriods();

        ArtPeriod GetArtPeriodById(Guid artPeriodId);

        ArtPeriodConfirmation CreateArtPeriod(ArtPeriod artPeriod);

        void UpdateArtPeriod(ArtPeriod artPeriod);

        void DeleteArtPeriod(Guid artPeriodId);

        bool SaveChanges();

        IEnumerable<ArtPeriod> FindArtPeriods(String? name, DateTime? start, DateTime? end);
    }
}
