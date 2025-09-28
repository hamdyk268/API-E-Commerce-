using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models.BasketModules;
using ServicesAbstractions;
using Shared.DataTransfareObjects.BasketModuleSDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class BasketService(IBasketRepository basketRepository , IMapper mapper) : IBasketService
    {
        public async Task<BasketDto> CreateOrUpdateBasket(BasketDto basket)
        {
            var CustomerBasket = mapper.Map<BasketDto, CustomerBasket>(basket);
           var createdOrUpdatedBasket=await basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
            if (createdOrUpdatedBasket != null)
                return await GetBasketAsync(basket.Id);
            else
                throw new Exception("Can not Create Or Update Basket Now");
        }

        public async Task<bool> DeleteBasketAsync(string key)
        {
          return await basketRepository.DeleteBasketAsync(key);
        }

        public async Task<BasketDto> GetBasketAsync(string key)
        {
            var Basket =await basketRepository.GetBasketAsync(key);
            if (Basket != null)
            return mapper.Map<CustomerBasket, BasketDto>(Basket);
            else
                throw new BasketNotFoundException(key);


        }
    }
}
