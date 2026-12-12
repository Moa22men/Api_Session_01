using AutoMapper;
using DominLayer.Contracts;
using DominLayer.Exceptions;
using DominLayer.Models;
using DominLayer.Models.OrderModule;
using Service.Specifications;
using ServiceAbstraction;
using Shared.DataTransferObjects.OrderModuleDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class OrderService(
        IMapper _mapper,
        IBasketRepository _basketRepository,
        IUnitOfWork _unitOfWork) : IOrderService
    {
        public async Task<OrderDto> CreateOrderAsync(OrderRequestDto requestDto, string buyerEmail)
        {
            var basket = await _basketRepository.GetBasketAsync(requestDto.BasketId)
                ?? throw new BasketNotFoundException(requestDto.BasketId);

            var productRepo = _unitOfWork.GetRepository<Product, int>();
            var orderItems = new List<OrderItem>();

            foreach (var item in basket.Items)
            {
                var product = await productRepo.GetByIdAsync(item.Id)
                    ?? throw new ProductNotFoundException(item.Id);

                var itemOrdered = new ProductItemOrdered
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    PictureUrl = product.PictureUrl
                };

                orderItems.Add(new OrderItem
                {
                    ItemOrdered = itemOrdered,
                    Price = product.Price,
                    Quantity = item.Quantity
                });
            }

            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(requestDto.DeliveryMethodId)
                ?? throw new DeliveryMethodNotFoundException(requestDto.DeliveryMethodId);

            var subtotal = orderItems.Sum(i => i.Price * i.Quantity);
            var shipToAddress = _mapper.Map<OrderAddress>(requestDto.ShipToAddress);

            var orderRepo = _unitOfWork.GetRepository<Order, Guid>();

            if (!string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var spec = new OrderByPaymentIntentIdSpecification(basket.PaymentIntentId);
                var existingOrder = await orderRepo.GetByIdAsync(spec);
                if (existingOrder is not null)
                {
                    orderRepo.Remove(existingOrder); 
                }
            }

            var order = new Order(buyerEmail, shipToAddress, deliveryMethod, orderItems, subtotal)
            {
                PaymentIntentId = basket.PaymentIntentId ?? string.Empty
            };

            await orderRepo.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<DeliveryMethodDto>> GetDeliveryMethodsAsync()
        {
            var methods = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<DeliveryMethodDto>>(methods);
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync(string buyerEmail)
        {
            var spec = new OrderSpecification(buyerEmail);
            var orders = await _unitOfWork.GetRepository<Order, Guid>().GetAllAsync(spec);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto> GetOrderByIdAsync(Guid id, string buyerEmail)
        {
            var spec = new OrderSpecification(id);
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(spec)
                ?? throw new OrderNotFoundException(id);

            if (!string.Equals(order.BuyerEmail, buyerEmail, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedException("You are not authorized to view this order.");

            return _mapper.Map<OrderDto>(order);
        }
    }
}
