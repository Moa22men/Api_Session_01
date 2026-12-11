using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.IdentityModuleDtos
{
    public record RegisterDto
    {
        [EmailAddress]
        public string Email { get; init; } = default!;
        public string Password { get; init; } = default!;
        public string? UserName { get; init; }
        public string DisplayName { get; init; } = default!;

        [Phone]
        public string? PhoneNumber { get; init; }
    }
}
