using System;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using Server.Data;
using Shared.DTOs.Orders;
using Shared.Models;
using Shared.Protocol;

namespace Server.Services
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;

        public OrderService() : this(new OrderRepository())
        {
        }

        public OrderService(OrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task HandleCreateOrderAsync(NetworkStream stream, Packet packet)
        {
            CreateOrderResponsePayload response;
            try
            {
                var payload = Packet.Unpack<CreateOrderRequestPayload>(packet.BodyBytes!);
                if (payload == null
                    || string.IsNullOrWhiteSpace(payload.CustomerName)
                    || string.IsNullOrWhiteSpace(payload.PhoneNumber)
                    || string.IsNullOrWhiteSpace(payload.DeliveryAddress)
                    || payload.Items == null
                    || payload.Items.Count == 0
                    || payload.Items.Any(x => x.Quantity <= 0 || x.UnitPrice < 0))
                {
                    response = new CreateOrderResponsePayload
                    {
                        Success = false,
                        Message = "Dữ liệu đặt đơn không hợp lệ hoặc giỏ hàng trống."
                    };
                }
                else
                {
                    Guid newOrderId = _orderRepository.CreateOrder(payload);
                    response = new CreateOrderResponsePayload
                    {
                        Success = true,
                        Message = "Đặt đơn thành công.",
                        OrderId = newOrderId
                    };
                }
            }
            catch (Exception ex)
            {
                response = new CreateOrderResponsePayload
                {
                    Success = false,
                    Message = $"Lỗi máy chủ khi tạo đơn: {ex.Message}"
                };
            }

            var bytes = Packet.Pack(MessageType.S2C_CreateOrderResponse, response);
            await PacketStream.WriteAsync(stream, bytes);
        }

        public async Task HandleGetOrderDetailAsync(NetworkStream stream, Packet packet)
        {
            GetOrderDetailResponsePayload response;
            try
            {
                var payload = Packet.Unpack<GetOrderDetailRequestPayload>(packet.BodyBytes!);
                if (payload == null || payload.OrderId == Guid.Empty)
                {
                    response = new GetOrderDetailResponsePayload
                    {
                        Success = false,
                        Message = "Mã đơn hàng không hợp lệ."
                    };
                }
                else
                {
                    var detail = _orderRepository.GetOrderDetailById(payload.OrderId);
                    if (detail == null)
                    {
                        response = new GetOrderDetailResponsePayload
                        {
                            Success = false,
                            Message = "Không tìm thấy đơn hàng."
                        };
                    }
                    else
                    {
                        response = new GetOrderDetailResponsePayload
                        {
                            Success = true,
                            Message = "Lấy chi tiết đơn thành công.",
                            OrderDetail = detail
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                response = new GetOrderDetailResponsePayload
                {
                    Success = false,
                    Message = $"Lỗi máy chủ khi lấy chi tiết đơn: {ex.Message}"
                };
            }

            var bytes = Packet.Pack(MessageType.S2C_GetOrderDetailResponse, response);
            await PacketStream.WriteAsync(stream, bytes);
        }

        public async Task<DataTable> GetAllOrdersAsync()
        {
            return await _orderRepository.GetAllOrdersAsync();
        }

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