using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObjects.IdentityModuleDtos
{
    public record AddressDto
    {
        public string FirstName { get; init; } = default!;
        public string LastName { get; init; } = default!;
        public string Street { get; init; } = default!;
        public string City { get; init; } = default!;
        public string Country { get; init; } = default!;
    }
}
