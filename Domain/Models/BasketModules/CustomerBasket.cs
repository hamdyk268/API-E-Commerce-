using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.BasketModules
{
    public class CustomerBasket
    {
        public string Id { get; set; } //Guid:Created from Client [fontEnd]
        public ICollection <BasketItems> Items { get; set; }
    }
}
