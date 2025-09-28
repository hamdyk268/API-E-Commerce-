using Shared;
using Shared.DataTransfareObjects.ProductMoDulesDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstractions
{
    public interface IproductService
    {
        //Get all product 
       Task<PaginationResponse<ProductDto>> GetAllProductsAsync(ProductQueryParameters queryParameters);
        //Get Product By id 
        Task<ProductDto> GetProductByIdAsync(int id);
        //get all brands 
        Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
        //get all types 
        Task<IEnumerable<TypeDto>> GetAllTypesAsync();
    }
}
