using AutoMapper;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;
using VebProdavnicaUmetnickihSlika.Models;

namespace VebProdavnicaUmetnickihSlika.Profiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            //CreateMap<OrderHeader, OrderHeaderDto>();
            //CreateMap<OrderHeaderCreationDto, OrderHeader>();
            //CreateMap<OrderHeaderUpdateDto, OrderHeader>();
            //CreateMap<OrderHeader, OrderHeader>();
            //CreateMap<OrderHeader, OrderHeaderConfirmation>();
            //CreateMap<OrderHeaderConfirmation, OrderHeaderConfirmationDto>();

            CreateMap<OrderHeader, OrderDto>();
            CreateMap<OrderCreationDto, OrderHeader>();
            CreateMap<OrderCreationDto, OrderDetail>();
            //CreateMap<OrderDetailCreationShortDto, OrderCreationDto>();
        }
    }
}
