using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.IdentityModuleDtos
{
    public record LoginDto
    {
        [EmailAddress]
        public string Email { get; init; } = default!;
        public string Password { get; init; } = default!;
    }
}
