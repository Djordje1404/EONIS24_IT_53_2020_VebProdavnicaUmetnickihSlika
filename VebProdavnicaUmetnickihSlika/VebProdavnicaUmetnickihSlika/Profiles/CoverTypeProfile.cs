using AutoMapper;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Profiles
{
    public class CoverTypeProfile : Profile
    {
        public CoverTypeProfile()
        {
            CreateMap<CoverType, CoverTypeDto>();
            CreateMap<CoverTypeCreationDto, CoverType>();
            CreateMap<CoverTypeUpdateDto, CoverType>();
            CreateMap<CoverType, CoverType>();
            CreateMap<CoverType, CoverTypeConfirmation>();
            CreateMap<CoverTypeConfirmation, CoverTypeConfirmationDto>();
        }
    }
}
