using AutoMapper;
using DominLayer.Contracts;
using DominLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ServiceAbstraction;
using Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Service
{
    public class ServiceManager(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IBasketRepository basketRepository,
    UserManager<ApplicationUser> _userManager,
    IOptions<JwtOptions> _options) : IServiceManager
    {
        private readonly Lazy<IProductService> _lazyProductService =
            new(() => new ProductService(unitOfWork, mapper));

        private readonly Lazy<IBasketService> _lazyBasketService =
            new(() => new BasketService(basketRepository, mapper));

        public IProductService ProductService => _lazyProductService.Value;
        public IBasketService BasketService => _lazyBasketService.Value;

        private readonly Lazy<IAuthenticationService> _lazyAuthenticationService =
            new(() => new AuthenticationService(_userManager, _options));

        public IAuthenticationService AuthenticationService => _lazyAuthenticationService.Value;
    }
}