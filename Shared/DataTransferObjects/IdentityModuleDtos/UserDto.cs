using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObjects.IdentityModuleDtos
{
    public record UserDto
    {
        public string Email { get; init; } = default!;
        public string DisplayName { get; init; } = default!;
        public string Token { get; init; } = default!;
    }
}
