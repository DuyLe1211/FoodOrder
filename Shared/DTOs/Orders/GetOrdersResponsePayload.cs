using System.Collections.Generic;

namespace Shared.DTOs.Orders
{
    public class GetOrdersResponsePayload
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public List<OrderSummaryDto> Orders { get; set; } = new List<OrderSummaryDto>();
    }
}