using AutoMapper;
using DominLayer.Contracts;
using DominLayer.Exceptions;
using DominLayer.Models;
using DominLayer.Models.OrderModule;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using Shared.DataTransferObjects.BasketModuleDtos;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PaymentService(
        IBasketRepository _basketRepository,
        IUnitOfWork _unitOfWork,
        IConfiguration _configuration,
        IMapper _mapper) : IPaymentService
    {
        public async Task<BasketDto> CreateOrUpdatePaymentIntentAsync(string basketId)
        {
            StripeConfiguration.ApiKey = _configuration["StripeSettings:SecretKey"];

            var basket = await _basketRepository.GetBasketAsync(basketId)
                ?? throw new BasketNotFoundException(basketId);

            var productRepo = _unitOfWork.GetRepository<DominLayer.Models.Product, int>();
            foreach (var item in basket.Items)
            {
                var product = await productRepo.GetByIdAsync(item.Id)
                    ?? throw new ProductNotFoundException(item.Id);
                item.Price = product.Price;
            }

            long shippingPriceCents = 0;
            if (basket.DeliveryMethodId.HasValue)
            {
                var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                    .GetByIdAsync(basket.DeliveryMethodId.Value)
                    ?? throw new DeliveryMethodNotFoundException(basket.DeliveryMethodId.Value);

                basket.ShippingPrice = deliveryMethod.Price;
                shippingPriceCents = (long)(deliveryMethod.Price * 100);
            }

            var itemsSubtotalCents = basket.Items.Sum(i => (long)(i.Price * 100) * i.Quantity);
            var totalAmountCents = itemsSubtotalCents + shippingPriceCents;

            var paymentIntentService = new PaymentIntentService();

            if (string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var createOptions = new PaymentIntentCreateOptions
                {
                    Amount = totalAmountCents,
                    Currency = "usd",
                    AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                    {
                        Enabled = true
                    }
                };

                var intent = await paymentIntentService.CreateAsync(createOptions);
                basket.PaymentIntentId = intent.Id;
                basket.ClientSecret = intent.ClientSecret;
            }
            else
            {
                var updateOptions = new PaymentIntentUpdateOptions
                {
                    Amount = totalAmountCents
                };

                await paymentIntentService.UpdateAsync(basket.PaymentIntentId, updateOptions);
            }

            await _basketRepository.CreateOrUpdateBasketAsync(basket);
            return _mapper.Map<BasketDto>(basket);
        }
    }
}
