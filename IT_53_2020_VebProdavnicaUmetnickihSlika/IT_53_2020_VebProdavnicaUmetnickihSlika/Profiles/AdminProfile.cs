using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Profiles
{
    public class AdminProfile : Profile
    {
        public AdminProfile()
        {
            CreateMap<Admin, Admin>();
        }
    }
}
