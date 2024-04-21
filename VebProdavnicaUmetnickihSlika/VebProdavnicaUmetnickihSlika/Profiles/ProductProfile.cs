using AutoMapper;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<ProductCreationDto, Product>();
            CreateMap<ProductUpdateDto, Product>();
            CreateMap<Product, Product>();
            CreateMap<Product, ProductConfirmation>();
            CreateMap<ProductConfirmation, ProductConfirmationDto>();
        }
    }
}
