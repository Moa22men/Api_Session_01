using DominLayer.Contracts.Specifications;
using DominLayer.Models;
using ServiceAbstraction.QueryParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace Service.Specifications
{
    public class ProductSpecification : BaseSpecification<Product>
    {
        public ProductSpecification()
            : base(null)
        {
            AddInclude(p => p.ProudctBrand);
            AddInclude(p => p.ProudctType);
        }

        public ProductSpecification(int id)
            : base(p => p.Id == id)
        {
            AddInclude(p => p.ProudctBrand);
            AddInclude(p => p.ProudctType);
        }

        public ProductSpecification(int? brandId, int? typeId, ProductSortOptions? sort)
            : base(BuildCriteria(brandId, typeId))
        {
            AddInclude(p => p.ProudctBrand);
            AddInclude(p => p.ProudctType);

            switch (sort)
            {
                case ProductSortOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    AddOrderBy(p => p.Name);
                    break;
            }
        }


        private static Expression<Func<Product, bool>>? BuildCriteria(ProductQueryParameters parameters)
        {
            Expression<Func<Product, bool>>? criteria = null;

            if (parameters.BrandId.HasValue)
            {
                Expression<Func<Product, bool>> brandFilter = p => p.BrandId == parameters.BrandId.Value;
                criteria = criteria is null ? brandFilter : criteria.AndAlso(brandFilter);
            }

            if (parameters.TypeId.HasValue)
            {
                Expression<Func<Product, bool>> typeFilter = p => p.TypeId == parameters.TypeId.Value;
                criteria = criteria is null ? typeFilter : criteria.AndAlso(typeFilter);
            }

            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var term = parameters.Search.Trim().ToLower();
                Expression<Func<Product, bool>> searchFilter =
                    p => p.Name.ToLower().Contains(term);
                criteria = criteria is null ? searchFilter : criteria.AndAlso(searchFilter);
            }

            return criteria;
        }

        public enum ProductSortOptions
        {
            NameAsc,
            PriceAsc,
            PriceDesc
        }


    }

}
