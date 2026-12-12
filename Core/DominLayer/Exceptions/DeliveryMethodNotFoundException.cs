using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DominLayer.Exceptions
{
    public sealed class DeliveryMethodNotFoundException(int id)
        : NotFoundException($"Delivery Method With Id {id} Is Not Found")
    {
    }
}