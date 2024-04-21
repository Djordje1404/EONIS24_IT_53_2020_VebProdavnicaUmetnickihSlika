using AutoMapper;
using System.IO;
using System.Numerics;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class ArtPeriodRepository : IArtPeriodRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IMapper mapper;

        public ArtPeriodRepository(ApplicationDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public ArtPeriodConfirmation CreateArtPeriod(ArtPeriod artPeriod)
        {
            var createdEntity = context.Add(artPeriod);
            return mapper.Map<ArtPeriodConfirmation>(createdEntity.Entity);
        }

        public void DeleteArtPeriod(Guid artPeriodId)
        {
            var artPeriod = GetArtPeriodById(artPeriodId);
            context.Remove(artPeriod);
        }

        public IEnumerable<ArtPeriod> FindArtPeriods(string? name, DateTime? start, DateTime? end)
        {
            var artPeriods = context.ArtPeriods.AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                artPeriods = artPeriods.Where(a => a.ArtPeriodName == name);
            }

            if (!string.IsNullOrEmpty(start.ToString()))
            {
                artPeriods = artPeriods.Where(a => a.StartDate == start);
            }

            if (!string.IsNullOrEmpty(end.ToString()))
            {
                artPeriods = artPeriods.Where(a => a.EndDate == end);
            }

            return artPeriods.ToList();
        }

        public ArtPeriod GetArtPeriodById(Guid artPeriodId)
        {
            return context.ArtPeriods.FirstOrDefault(e => e.ArtPeriodId == artPeriodId);
        }

        public List<ArtPeriod> GetArtPeriods()
        {
            return context.ArtPeriods.ToList();
        }

        public bool SaveChanges()
        {
            return context.SaveChanges() > 0;
        }

        public void UpdateArtPeriod(ArtPeriod artPeriod)
        {
            
        }
    }
}
