using AutoMapper;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Profiles
{
    public class OrderHeaderProfile : Profile
    {
        public OrderHeaderProfile()
        {
            CreateMap<OrderHeader, OrderHeaderDto>();
            CreateMap<OrderHeaderCreationDto, OrderHeader>();
            CreateMap<OrderHeaderUpdateDto, OrderHeader>();
            CreateMap<OrderHeader, OrderHeader>();
            CreateMap<OrderHeader, OrderHeaderConfirmation>();
            CreateMap<OrderHeaderConfirmation, OrderHeaderConfirmationDto>();
        }
    }
}
