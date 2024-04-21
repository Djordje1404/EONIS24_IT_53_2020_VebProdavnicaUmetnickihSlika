using AutoMapper;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class CoverTypeRepository : ICoverTypeRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IMapper mapper;

        public CoverTypeRepository(ApplicationDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }
        
        public CoverTypeConfirmation CreateCoverType(CoverType coverType)
        {
            var createdCoverType = context.Add(coverType);
            return mapper.Map<CoverTypeConfirmation>(createdCoverType.Entity);
        }

        public void DeleteCoverType(Guid coverTypeId)
        {
            var coverType = GetCoverTypeById(coverTypeId);
            context.Remove(coverType);
        }

        public CoverType GetCoverTypeById(Guid coverTypeId)
        {
            return context.CoverTypes.FirstOrDefault(e => e.CoverTypeId == coverTypeId);
        }

        public List<CoverType> GetCoverTypes()
        {
            return context.CoverTypes.ToList();
        }

        public bool SaveChanges()
        {
            return context.SaveChanges() > 0;
        }

        public void UpdateCoverType(CoverType coverType)
        {
            
        }
    }
}
