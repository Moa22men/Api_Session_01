using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObjects.OrderModuleDtos;
using System.Security.Claims;

namespace Presentation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController(IServiceManager _serviceManager) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder(OrderRequestDto requestDto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email)!;
            var order = await _serviceManager.OrderService.CreateOrderAsync(requestDto, email);
            return Ok(order);
        }

        [AllowAnonymous]
        [HttpGet("DeliveryMethods")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDto>>> GetDeliveryMethods()
        {
            var methods = await _serviceManager.OrderService.GetDeliveryMethodsAsync();
            return Ok(methods);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders()
        {
            var email = User.FindFirstValue(ClaimTypes.Email)!;
            var orders = await _serviceManager.OrderService.GetAllOrdersAsync(email);
            return Ok(orders);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderDto>> GetOrderById(Guid id)
        {
            var email = User.FindFirstValue(ClaimTypes.Email)!;
            var order = await _serviceManager.OrderService.GetOrderByIdAsync(id, email);
            return Ok(order);
        }
    }
}
