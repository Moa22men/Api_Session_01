using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Shared.DataTransferObjects.IdentityModuleDtos;

namespace Shared.DataTransferObjects.OrderModuleDtos
{
    public record OrderDto
    {
        public Guid Id { get; init; }
        public string BuyerEmail { get; init; } = default!;
        public DateTimeOffset OrderDate { get; init; }
        public AddressDto ShipToAddress { get; init; } = default!;
        public string DeliveryMethod { get; init; } = default!;
        public decimal DeliveryCost { get; init; }
        public IReadOnlyList<OrderItemDto> OrderItems { get; init; } = [];
        public decimal Subtotal { get; init; }
        public decimal Total { get; init; }
        public string Status { get; init; } = default!;
    }
}
