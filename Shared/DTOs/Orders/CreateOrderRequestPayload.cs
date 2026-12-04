using System;
using System.Collections.Generic;

namespace Shared.DTOs.Orders
{
    public class CreateOrderRequestPayload
    {
        public Guid? UserId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public decimal ShippingFee { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }
}