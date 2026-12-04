using System;

namespace Shared.DTOs.Orders
{
    public class CreateOrderResponsePayload
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid? OrderId { get; set; }
    }
}