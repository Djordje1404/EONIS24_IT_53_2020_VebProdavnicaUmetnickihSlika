using AutoMapper;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Profiles
{
    public class ArtistProfile : Profile
    {
        public ArtistProfile()
        {
            CreateMap<Artist, ArtistDto>();
            CreateMap<ArtistCreationDto, Artist>();
            CreateMap<ArtistUpdateDto, Artist>();
            CreateMap<Artist, Artist>();
            CreateMap<Artist, ArtistConfirmation>();
            CreateMap<ArtistConfirmation, ArtistConfirmationDto>();
        }
    }
}
