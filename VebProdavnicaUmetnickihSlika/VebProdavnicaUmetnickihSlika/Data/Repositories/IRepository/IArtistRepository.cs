using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IArtistRepository
    {
        List<Artist> GetArtists();

        Artist GetArtistById(Guid artistId);

        ArtistConfirmation CreateArtist(Artist artist);

        void UpdateArtist(Artist artist);

        void DeleteArtist(Guid artistId);

        bool SaveChanges();
    }
}
