using AutoMapper;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Profiles
{
    public class AdminProfile : Profile
    {
        public AdminProfile()
        {
            CreateMap<Admin, AdminDto>();
            CreateMap<AdminCreationDto, Admin>();
            CreateMap<AdminUpdateDto, Admin>();
            CreateMap<Admin, Admin>();
            CreateMap<Admin, AdminConfirmation>();
            CreateMap<AdminConfirmation, AdminConfirmationDto>();
        }
    }
}
