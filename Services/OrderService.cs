using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models.OrdeRModules;
using Domain.Models.ProductsModules;
using ServicesAbstractions;
using Shared.DataTransfareObjects.IDintityDTOs;
using Shared.DataTransfareObjects.OrderDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class OrderService(IMapper _mapper,IBasketRepository _basketRepository ,IUnitOfWork _unitOfWork) : IOrderService
    {
        public async Task<OrderToReturnDto> CreateOrder(OrderDto orderDto, string email)
        {
            //Map Addrees to order Adrress
           var OrderAddress = _mapper.Map<AddressDto , OrderAddress>(orderDto.Address);
             //GetBasket
             var Basket =await _basketRepository.GetBasketAsync(orderDto.BasketId)
                ?? throw new BasketNotFoundException(orderDto.BasketId);
            //Create Order itemList
            List<OrderItem> OrderItems = [];
            var productRepo = _unitOfWork.GetRopository<Product, int>();

            foreach(var item in Basket.Items)
            {
                var product = await productRepo.GetByIdAsync(item.Id)
                    ??throw new ProductNotFoundException(item.Id);
                var order1Item = new OrderItem()
                {
                    Product = new ProductItemOrdered()
                    {
                        ProductId = product.Id,
                        PictureUrl = product.PictureUrl,
                        ProductName = product.Name,
                    },
                    Price = product.Price,
                    Quantity= item.Quantity,
                };
                OrderItems.Add(order1Item);


            }
            //Get delivaryMethod 
            var DelivaryMethod =await _unitOfWork.GetRopository<DeliveryMethod,int>().GetByIdAsync(orderDto.DeliveryMethodId)
                                ?? throw new DelivaryMethodNotFoundException(orderDto.DeliveryMethodId);

            //collection sub total
            var SubTotal = OrderItems.Sum(I => I.Quantity * I.Price);

            var Order = new Order(email,OrderAddress,DelivaryMethod,OrderItems, SubTotal);
           await _unitOfWork.GetRopository<Order, Guid>().AddAsync(Order);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<Order,OrderToReturnDto>(Order);
        }
    }
}
