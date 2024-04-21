using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface ICoverTypeRepository
    { 
        List<CoverType> GetCoverTypes();

        CoverType GetCoverTypeById(Guid coverTypeId);

        CoverTypeConfirmation CreateCoverType(CoverType coverType);

        void UpdateCoverType(CoverType coverType);

        void DeleteCoverType(Guid coverTypeId);

        bool SaveChanges();
        IEnumerable<CoverType> FindCoverType(String? name);
    }
}
