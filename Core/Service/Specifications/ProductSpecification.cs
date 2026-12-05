using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DominLayer.Contracts.Specifications;
using DominLayer.Models;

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
    }
}
