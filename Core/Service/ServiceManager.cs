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
    public class ServiceManager(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IBasketRepository basketRepository) : IServiceManager
    {
        private readonly Lazy<IProductService> _lazyProductService =
            new(() => new ProductService(unitOfWork, mapper));

        private readonly Lazy<IBasketService> _lazyBasketService =
            new(() => new BasketService(basketRepository, mapper));

        public IProductService ProductService => _lazyProductService.Value;
        public IBasketService BasketService => _lazyBasketService.Value;


    }
}