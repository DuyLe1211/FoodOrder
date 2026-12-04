using System;
using System.Text.Json.Serialization;

namespace Shared.DTOs.Orders
{
    public class OrderItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }

        [JsonIgnore]
        public decimal SubTotal => UnitPrice * Quantity;
    }
}