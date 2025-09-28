using Shared.DataTransfareObjects.OrderDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstractions
{
    public interface IOrderService
    {
        // Service Create Order
        //Take Basket Id , Shipping Address ,Delivery Method Id , Customer Email هتاخدorderDto return 
        //And Return Order Details (Id, UserName , orderData,Items (product Name - Picture Url - Price -Quantity) 
        // Adress , Delivery Method , Order status Value , sub Total ,Total price)
        Task<OrderToReturnDto> CreateOrder(OrderDto orderDto,string email);



    }
}
