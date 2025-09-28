using AutoMapper;
using Domain.Models.OrdeRModules;
using Shared.DataTransfareObjects.IDintityDTOs;
using Shared.DataTransfareObjects.OrderDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    internal class OrderProfile:Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDto, OrderService>();
            CreateMap<Order, OrderDto>()
                .ForMember(D => D.DeliveryMethodId, O => O.MapFrom(S => S.DeliveryMethod.ShortName));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(D => D.ProductName, O => O.MapFrom(S => S.Product.ProductName))
                .ForMember(D => D.PictureUrl, O => O.MapFrom(S => S.Product.PictureUrl));


        }
    }
}
