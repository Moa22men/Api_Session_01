using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DominLayer.Contracts.Specifications;
using DominLayer.Models;
using System.Linq.Expressions;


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
            AddInclude(p => p.ProudctBrand);
            AddInclude(p => p.ProudctType);
        }

        public ProductSpecification(int? brandId, int? typeId)
            : base(BuildCriteria(brandId, typeId))
        {
            AddInclude(p => p.ProudctBrand);
            AddInclude(p => p.ProudctType);
        }

        private static Expression<Func<Product, bool>>? BuildCriteria(int? brandId, int? typeId)
        {
            Expression<Func<Product, bool>>? criteria = null;

            if (brandId.HasValue)
            {
                Expression<Func<Product, bool>> brandFilter = p => p.BrandId == brandId.Value;
                criteria = criteria is null ? brandFilter : criteria.AndAlso(brandFilter);
            }

            if (typeId.HasValue)
            {
                Expression<Func<Product, bool>> typeFilter = p => p.TypeId == typeId.Value;
                criteria = criteria is null ? typeFilter : criteria.AndAlso(typeFilter);
            }

            return criteria;
        }
}
