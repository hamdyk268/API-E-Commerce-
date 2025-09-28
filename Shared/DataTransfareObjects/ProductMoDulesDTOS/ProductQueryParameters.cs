using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransfareObjects.ProductMoDulesDTOS
{
    public class ProductQueryParameters
    {
        private const int DefaultPageSize = 5; //علشان لو مبعتش pagesize يكون عندي 5
        private const int MaxPageSize = 10;
        private int pageSize = DefaultPageSize;

        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public ProductSortingOption Options { get; set; }
        public string? Search { get; set; }
        public int PageIndex { get; set; } = 1; //واحد غلشان اقوله هاتلي اول صفحه 
        public int PageSize { get => pageSize; set => pageSize = value > 0 && value < MaxPageSize ? value : DefaultPageSize; }
    }
}
