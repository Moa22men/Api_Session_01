using AutoMapper;
using DominLayer.Contracts;
using DominLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ServiceAbstraction;
using ServiceAbstraction.ServiceAbstraction;
using Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ServiceManager(
        Func<IProductService> _productServiceFactory,
        Func<IBasketService> _basketServiceFactory,
        Func<IAuthenticationService> _authServiceFactory,
        Func<IOrderService> _orderServiceFactory,
        Func<IPaymentService> _paymentServiceFactory) : IServiceManager
    {
        private readonly Lazy<IProductService> _productService = new(_productServiceFactory);
        private readonly Lazy<IBasketService> _basketService = new(_basketServiceFactory);
        private readonly Lazy<IAuthenticationService> _authService = new(_authServiceFactory);
        private readonly Lazy<IOrderService> _orderService = new(_orderServiceFactory);
        private readonly Lazy<IPaymentService> _paymentService = new(_paymentServiceFactory);

        public IProductService ProductService => _productService.Value;
        public IBasketService BasketService => _basketService.Value;
        public IAuthenticationService AuthenticationService => _authService.Value;
        public IOrderService OrderService => _orderService.Value;
        public IPaymentService PaymentService => _paymentService.Value;
    }
}