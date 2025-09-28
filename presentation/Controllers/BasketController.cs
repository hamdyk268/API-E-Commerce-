using Microsoft.AspNetCore.Mvc;
using ServicesAbstractions;
using Shared.DataTransfareObjects.BasketModuleSDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class BasketController(IServiceManager _serviceManager): ControllerBase
    {
        //Get Basket
        [HttpGet] //Get BaseUrl/api/Basket
        public async Task<ActionResult<BasketDto>> GetBasket(string key)
        {
            var Basket =await _serviceManager.BasketService.GetBasketAsync(key);
            return Ok(Basket);
        }
        //Create or update
        [HttpPost] //post BaseUrl/api / basket
        public async Task<ActionResult<BasketDto>>CreateOrUpdateBasket(BasketDto basket)
        {
            var Basket =await _serviceManager.BasketService.CreateOrUpdateBasket(basket);
            return Ok(Basket);
        }
        //Delete Basket 
        [HttpDelete("{Key}")] //Delete BaseUrl/api /basket/ll
        public async Task<ActionResult<bool>> DeleteBasket(string Key)
        {
         var Result= await _serviceManager.BasketService.DeleteBasketAsync(Key);
            return Ok(Result);
        }


    }
}
