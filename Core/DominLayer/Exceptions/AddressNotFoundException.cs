using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DominLayer.Exceptions
{
    public sealed class AddressNotFoundException(string userName)
        : NotFoundException($"Address For User {userName} Is Not Found")
    {
    }
}
