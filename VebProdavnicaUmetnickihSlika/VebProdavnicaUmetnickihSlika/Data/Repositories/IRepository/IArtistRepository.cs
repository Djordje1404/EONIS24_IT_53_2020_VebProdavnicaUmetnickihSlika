using System.Linq.Expressions;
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

        IEnumerable<Artist> FindArtists(String? firstName, String? lastName, DateTime? dateOfBirth);
    }
}
