using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Shared.DataTransferObjects.OrderModuleDtos;

namespace ServiceAbstraction
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(OrderRequestDto requestDto, string buyerEmail);
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync(string buyerEmail);
        Task<OrderDto> GetOrderByIdAsync(Guid id, string buyerEmail);
        Task<IEnumerable<DeliveryMethodDto>> GetDeliveryMethodsAsync();
    }
}
