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
    public class ProductCountSpecifications:BaseSpecification<Product , int>
    {
        public ProductCountSpecifications(ProductQueryParameters parameters):base(ApplyCritria(parameters))
        {
            
        }
        private static Expression<Func<Product, bool>> ApplyCritria(ProductQueryParameters parameters)
        {
            return product =>
                        (!parameters.BrandId.HasValue || product.BrandId == parameters.BrandId.Value) &&
                        (!parameters.TypeId.HasValue || product.TypeId == parameters.TypeId.Value) &&
                        (string.IsNullOrEmpty(parameters.Search) ||
                        product.Name.ToLower().Contains(parameters.Search.ToLower()));
        }
    }
}
