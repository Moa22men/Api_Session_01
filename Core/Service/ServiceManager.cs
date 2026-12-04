using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using DominLayer.Contracts;
using ServiceAbstraction;

namespace Service
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IProductService> _lazyProductService;

        public ServiceManager(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _lazyProductService = new Lazy<IProductService>(() => new ProductService(unitOfWork, mapper));
        }

        public IProductService ProductService => _lazyProductService.Value;
    }
}