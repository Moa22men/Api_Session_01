using DominLayer.Contracts.Specifications;
using DominLayer.Models;
using ServiceAbstraction.QueryParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class ProductCountSpecification : BaseSpecification<Product>
    {
        public ProductCountSpecification(ProductQueryParameters parameters)
              : base(BuildCountCriteria(parameters))
        {
        }

        private static System.Linq.Expressions.Expression<Func<Product, bool>>? BuildCountCriteria(
            ProductQueryParameters parameters)
        {
            return new ProductSpecification(parameters).Criteria;
        }
    }
}
