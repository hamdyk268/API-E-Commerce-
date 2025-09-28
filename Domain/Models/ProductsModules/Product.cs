using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.ProductsModules
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } //= default!;
        public string PictureUrl { get; set; } //= default!;
        public decimal Price { get; set; }
        public productBrand productBrand { get; set; } //navigation prop [one]
        public int BrandId { get; set; } //fk
        public ProductType productType { get; set; }  //navigation prop [one ]
        public int TypeId { get; set; }

    }
}
