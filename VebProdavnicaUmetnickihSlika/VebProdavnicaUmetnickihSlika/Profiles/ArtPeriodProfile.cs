using AutoMapper;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Profiles
{
    public class ArtPeriodProfile : Profile
    {
        public ArtPeriodProfile()
        {
            CreateMap<ArtPeriod, ArtPeriodDto>();
            CreateMap<ArtPeriodCreationDto, ArtPeriod>();
            CreateMap<ArtPeriodUpdateDto, ArtPeriod>();
            CreateMap<ArtPeriod, ArtPeriod>();
            CreateMap<ArtPeriod, ArtPeriodConfirmation>();
            CreateMap<ArtPeriodConfirmation, ArtPeriodConfirmationDto>();
        }
    }
}
