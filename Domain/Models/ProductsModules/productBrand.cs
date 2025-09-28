using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.ProductsModules
{
    public class productBrand : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        //لو محتاجه من عند البراند اجيب كل product دي ف هعمل nav prop many 

    }
}
