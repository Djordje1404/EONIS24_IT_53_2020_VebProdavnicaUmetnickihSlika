using AutoMapper;
using VebProdavnicaUmetnickihSlika.Data;
using VebProdavnicaUmetnickihSlika.Data.Repositories;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class ArtistRepository : IArtistRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IMapper mapper;

        public ArtistRepository(ApplicationDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public ArtistConfirmation CreateArtist(Artist artist)
        {
            var createdEntity = context.Add(artist);
            return mapper.Map<ArtistConfirmation>(createdEntity.Entity);
        }

        public void DeleteArtist(Guid artistId)
        {
            var artist = GetArtistById(artistId);
            context.Remove(artist);
        }

        public Artist GetArtistById(Guid artistId)
        {
            return context.Artists.FirstOrDefault(e => e.ArtistId == artistId);
        }

        public List<Artist> GetArtists()
        {
            return context.Artists.ToList();
        }

        public bool SaveChanges()
        {
            return context.SaveChanges() > 0;
        }

        public void UpdateArtist(Artist artist)
        {
            
        }
    }
}
