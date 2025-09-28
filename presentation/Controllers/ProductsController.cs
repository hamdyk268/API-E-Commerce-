using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstractions;
using Shared;
using Shared.DataTransfareObjects.ProductMoDulesDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")] //baseUrl/api/products
    public class ProductsController(IServiceManager _servicManager):ControllerBase
    {
        //GetAllProducts
        [HttpGet]
        [Authorize]
        //Get BaseUrl /api / products
        public async Task<ActionResult<PaginationResponse<ProductDto>>> GetAllProducts([FromQuery]ProductQueryParameters queryParameters)
        {
            var products = await _servicManager.productService.GetAllProductsAsync(queryParameters); 
            return Ok(products);
        }
        //Get product By Id
        [HttpGet ("{id:int}")]
        //get  BaseUrl /api / product/10   URl بتاعه
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _servicManager.productService.GetProductByIdAsync(id);
            return Ok(product);
        }

        //Get All Type
        [HttpGet("types")]
        //Get BaseUrl /api /products/types  /Url اللي هوصل بيه وهنا بميزه بحاجه 
        public async Task <ActionResult<IEnumerable<TypeDto>>> GetTypes()
        {
            var types = await _servicManager.productService.GetAllTypesAsync();
            return Ok(types);
        }
        //Get All Brands 
        [HttpGet("brands")]
        //BaseUrl / Api /products /brands
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetBrands()
        {
            var brands = await _servicManager.productService.GetAllBrandsAsync();
            return Ok(brands);
        }
    }
}
