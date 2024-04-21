using AutoMapper;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Profiles
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<Customer, CustomerDto>();
            CreateMap<CustomerCreationDto, Customer>();
            CreateMap<CustomerUpdateDto, Customer>();
            CreateMap<Customer, Customer>();
            CreateMap<Customer, CustomerConfirmation>();
            CreateMap<CustomerConfirmation, CustomerConfirmationDto>();
        }
    }
}
