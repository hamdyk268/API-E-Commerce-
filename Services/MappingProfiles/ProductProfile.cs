using AutoMapper;
using Domain.Models.ProductsModules;
using Microsoft.Extensions.Options;
using Shared.DataTransfareObjects.ProductMoDulesDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(dist => dist.BrandName, Options => Options.MapFrom(src => src.productBrand.Name))
                .ForMember(dist => dist.TypeName, Options => Options.MapFrom(src => src.productType.Name));

            CreateMap<ProductType, TypeDto>();
            CreateMap<productBrand, BrandDto>();
                
        }
    }
}
