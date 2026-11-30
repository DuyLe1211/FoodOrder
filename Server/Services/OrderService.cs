using Server.Data;
using Shared.Models;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Server.Services
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;

        public OrderService()
        {
            _orderRepository = new OrderRepository();
        }

        public async Task<DataTable> GetAllOrdersAsync()
        {
            return await _orderRepository.GetAllOrdersAsync();
        }

        // Kiểm tra điều kiện hợp lệ rồi mới gọi Repository cập nhật cột Status
        public async Task<(bool Success, string Message)> ChangeOrderStatusAsync(
            Guid orderId, OrderStatus currentStatus, OrderStatus newStatus)
        {
            if (orderId == Guid.Empty)
                return (false, "Mã đơn hàng không hợp lệ.");

            if (currentStatus == newStatus)
                return (false, "Đơn hàng đang ở trạng thái này rồi.");

            if (currentStatus == OrderStatus.Completed || currentStatus == OrderStatus.Cancelled)
                return (false, "Không thể đổi trạng thái đơn đã hoàn thành hoặc đã hủy.");

            bool updated = await _orderRepository.UpdateOrderStatusAsync(orderId, newStatus);
            return updated
                ? (true, "Cập nhật trạng thái đơn hàng thành công.")
                : (false, "Cập nhật thất bại. Vui lòng kiểm tra kết nối cơ sở dữ liệu.");
        }
    }
}