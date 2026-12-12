using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DominLayer.Models.OrderModule
{
    public class OrderItem : BaseEntity<int>
    {
        public ProductItemOrdered ItemOrdered { get; set; } = default!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class Order : BaseEntity<Guid>
    {
        public Order() { }

        public Order(
            string buyerEmail,
            OrderAddress shipToAddress,
            DeliveryMethod deliveryMethod,
            ICollection<OrderItem> items,
            decimal subtotal)
        {
            BuyerEmail = buyerEmail;
            ShipToAddress = shipToAddress;
            DeliveryMethod = deliveryMethod;
            OrderItems = items;
            Subtotal = subtotal;
        }

        public string BuyerEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderAddress ShipToAddress { get; set; } = default!;
        public DeliveryMethod DeliveryMethod { get; set; } = default!;
        public int DeliveryMethodId { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = [];
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
        public decimal Subtotal { get; set; }
        public string PaymentIntentId { get; set; } = string.Empty;

        public decimal GetTotal() => Subtotal + DeliveryMethod.Price;
    }
}
