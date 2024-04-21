using AutoMapper;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Profiles
{
    public class OrderDetailProfile : Profile
    {
        public OrderDetailProfile()
        {
            CreateMap<OrderDetail, OrderDetailDto>();
            CreateMap<OrderDetailCreationDto, OrderDetail>();
            CreateMap<OrderDetailUpdateDto, OrderDetail>();
            CreateMap<OrderDetail, OrderDetail>();
            CreateMap<OrderDetail, OrderDetailConfirmation>();
            CreateMap<OrderDetailConfirmation, OrderDetailConfirmationDto>();
        }
    }
}
