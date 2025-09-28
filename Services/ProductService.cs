using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models.ProductsModules;
using Services.Spoecifications;
using ServicesAbstractions;
using Shared;
using Shared.DataTransfareObjects.ProductMoDulesDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductService(IUnitOfWork _unitOfWork , IMapper _mapper) : IproductService
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
            var Repo = _unitOfWork.GetRopository<productBrand, int>();
            var Brands =await Repo.GetAllAsync();
            var BransDto = _mapper.Map<IEnumerable<productBrand>,IEnumerable<BrandDto>>(Brands);
            return BransDto;
        }

        public async Task<PaginationResponse<ProductDto>> GetAllProductsAsync(ProductQueryParameters parameters)
        {
            var specifications = new ProductWithTypeAndBrandSpecification(parameters);
            var Repo = _unitOfWork.GetRopository<Product, int>();
            var products =await Repo.GetAllAsync(specifications);
            var Data= _mapper.Map<IEnumerable<Product> ,IEnumerable<ProductDto>>(products);
            var ProductCount = products.Count();
            var countSpec = new ProductCountSpecifications(parameters);
            var totolCount = await Repo.Countasync(countSpec);
            return new PaginationResponse<ProductDto>(parameters.PageIndex, ProductCount, totolCount, Data);
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRopository<ProductType , int >().GetAllAsync();
            return _mapper.Map <IEnumerable<ProductType> , IEnumerable<TypeDto>>(types);
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var specifications = new ProductWithTypeAndBrandSpecification(id);
            var product =await _unitOfWork.GetRopository<Product , int >().GetByIdAsync(specifications);
            if(product is null)
            {
                throw new ProductNotFoundException(id);
            }
            return _mapper.Map<Product, ProductDto>(product);
        }
    }
}
