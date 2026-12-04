namespace Shared.DTOs.Orders
{
    public class GetOrderDetailResponsePayload
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public OrderDetailDto? OrderDetail { get; set; }
    }
}