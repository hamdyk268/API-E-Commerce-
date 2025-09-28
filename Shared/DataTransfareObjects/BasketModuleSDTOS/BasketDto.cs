using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransfareObjects.BasketModuleSDTOS
{
    public class BasketDto
    {
        public string Id { get; set; } //Guid:Created from Client [fontEnd]
        public ICollection<BasketItemDto> Items { get; set; }
    }
}
