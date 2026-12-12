using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Shared.DataTransferObjects.IdentityModuleDtos;

namespace Shared.DataTransferObjects.OrderModuleDtos
{
    public record OrderRequestDto
    {
        public string BasketId { get; init; } = default!;
        public int DeliveryMethodId { get; init; }
        public AddressDto ShipToAddress { get; init; } = default!;
    }
}
