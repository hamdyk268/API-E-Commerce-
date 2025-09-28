using Domain.Models.ProductsModules;
using Shared.DataTransfareObjects.ProductMoDulesDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Spoecifications
{
    internal class ProductWithTypeAndBrandSpecification :BaseSpecification<Product,int>
    {
        //use thid ctor to create guery to get product by id 
        public ProductWithTypeAndBrandSpecification(int id )
            :base (product=>product.Id==id) //criteria 
        {
            //Add include 
            AddIncludes(p => p.productBrand);
            AddIncludes(p => p.productType);
        }
        public ProductWithTypeAndBrandSpecification(ProductQueryParameters parameters)
            : base(ApplyCritria(parameters))

        {
            //Add Include 
            AddIncludes(p => p.productBrand);
            AddIncludes(p => p.productType);

            ApplySorting(parameters);
            ApplyPagination(parameters.PageSize, parameters.PageIndex);
        }

        private static Expression<Func<Product, bool>> ApplyCritria(ProductQueryParameters parameters)
        {
            return product =>
                        (!parameters.BrandId.HasValue || product.BrandId == parameters.BrandId.Value) &&
                        (!parameters.TypeId.HasValue || product.TypeId == parameters.TypeId.Value) &&
                        (string.IsNullOrEmpty(parameters.Search) || product.Name.ToLower().Contains(parameters.Search.ToLower()));
        }

        private void ApplySorting(ProductQueryParameters parameters)
        {
            switch (parameters.Options)
            {
                case ProductSortingOption.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;
                case ProductSortingOption.NameDesc:
                    AddOrderByDescending(P => P.Name);
                    break;
                case ProductSortingOption.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;
                case ProductSortingOption.PriceDesc:
                    AddOrderByDescending(P => P.Price);
                    break;
                default:
                    break;

            }
        }
    }
}
