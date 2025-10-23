using AutoMapper;
using Domain.Entities.ProductModule;
using Shared.Dtos.Product;

namespace Services.MappingProfiles
{
    internal class ProductProfile : Profile
    {
        public ProductProfile()
        {
            //Not Relate if we have single or multi like IEnumerable, List
            CreateMap<ProductBrand, BrandResultDto>();
            CreateMap<ProductType, TypeResultDto>();
            CreateMap<Product, ProductResultDto>()
                .ForMember(dest => dest.ProductBrand, options => options.MapFrom(src => src.ProductBrand.Name))
                .ForMember(dest => dest.ProductType, options => options.MapFrom(src => src.ProductType.Name))
                .ForMember(dest => dest.PictureUrl, options => 
                options.MapFrom<PictureUrlResolver>());

        }
    }
}
