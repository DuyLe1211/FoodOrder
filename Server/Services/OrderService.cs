using System;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using Server.Data;
using Server.Network;
using Shared.DTOs.Admin;
using Shared.DTOs.Orders;
using Shared.Models;
using Shared.Protocol;

namespace Server.Services
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;
        private readonly AdminProductRepository _productRepository;

        public OrderService() : this(new OrderRepository())
        {
        }

        public OrderService(OrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = new AdminProductRepository();
        }

        public async Task EmitOrderUpdatedSignal()
        {
            await ServerListener.BroadcastAsync(Packet.Pack(MessageType.EVT_OrderUpdated));
        }

        public async Task EmitMenuUpdatedSignal()
        {
            await ServerListener.BroadcastAsync(Packet.Pack(MessageType.EVT_MenuUpdated));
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
                    await EmitOrderUpdatedSignal();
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

        public async Task HandleGetAdminOrdersAsync(NetworkStream stream)
        {
            GetAdminOrdersResponsePayload response;
            try
            {
                var orders = await _orderRepository.GetAdminOrdersAsync();
                response = new GetAdminOrdersResponsePayload
                {
                    Success = true,
                    Message = "Lấy danh sách đơn hàng thành công.",
                    Orders = orders
                };
            }
            catch (Exception ex)
            {
                response = new GetAdminOrdersResponsePayload
                {
                    Success = false,
                    Message = $"Lỗi khi tải đơn hàng: {ex.Message}"
                };
            }

            var bytes = Packet.Pack(MessageType.S2C_GetAdminOrdersResponse, response);
            await PacketStream.WriteAsync(stream, bytes);
        }

        public async Task HandleUpdateOrderStatusAsync(NetworkStream stream, Packet packet)
        {
            AdminActionResponsePayload response;
            try
            {
                var payload = Packet.Unpack<UpdateOrderStatusRequestPayload>(packet.BodyBytes!);
                if (payload == null || payload.OrderId == Guid.Empty)
                {
                    response = new AdminActionResponsePayload { Success = false, Message = "Mã đơn không hợp lệ." };
                }
                else
                {
                    var currentStatus = (OrderStatus)payload.CurrentStatus;
                    var newStatus = (OrderStatus)payload.NewStatus;

                    if (currentStatus == newStatus)
                        response = new AdminActionResponsePayload { Success = false, Message = "Đơn hàng đang ở trạng thái này rồi." };
                    else if (currentStatus == OrderStatus.Completed || currentStatus == OrderStatus.Cancelled)
                        response = new AdminActionResponsePayload { Success = false, Message = "Không thể đổi trạng thái đơn đã hoàn thành hoặc đã hủy." };
                    else
                    {
                        bool updated = await _orderRepository.UpdateOrderStatusAsync(payload.OrderId, newStatus);
                        await EmitOrderUpdatedSignal();
                        response = new AdminActionResponsePayload
                        {
                            Success = updated,
                            Message = updated ? "Cập nhật trạng thái đơn hàng thành công." : "Không tìm thấy đơn hàng để cập nhật."
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                response = new AdminActionResponsePayload { Success = false, Message = $"Lỗi máy chủ: {ex.Message}" };
            }

            var bytes = Packet.Pack(MessageType.S2C_UpdateOrderStatusResponse, response);
            await PacketStream.WriteAsync(stream, bytes);
        }

        public async Task HandleGetAdminProductsAsync(NetworkStream stream)
        {
            GetAdminProductsResponsePayload response;
            try
            {
                var products = await _productRepository.GetAllProductsAsync();
                response = new GetAdminProductsResponsePayload
                {
                    Success = true,
                    Message = "Lấy thực đơn thành công.",
                    Products = products
                };
            }
            catch (Exception ex)
            {
                response = new GetAdminProductsResponsePayload
                {
                    Success = false,
                    Message = $"Lỗi khi tải thực đơn: {ex.Message}"
                };
            }

            var bytes = Packet.Pack(MessageType.S2C_GetAdminProductsResponse, response);
            await PacketStream.WriteAsync(stream, bytes);
        }

        public async Task HandleGetAdminCustomersAsync(NetworkStream stream)
        {
            GetAdminCustomersResponsePayload response;
            try
            {
                var customers = await _productRepository.GetAllCustomersAsync();
                response = new GetAdminCustomersResponsePayload
                {
                    Success = true,
                    Message = "Tải danh sách khách hàng thành công.",
                    Customers = customers
                };
            }
            catch (Exception ex)
            {
                response = new GetAdminCustomersResponsePayload
                {
                    Success = false,
                    Message = $"Lỗi tải danh sách khách hàng: {ex.Message}"
                };
            }

            var bytes = Packet.Pack(MessageType.S2C_GetAdminCustomersResponse, response);
            await PacketStream.WriteAsync(stream, bytes);
        }

        public async Task HandleAddProductAsync(NetworkStream stream, Packet packet)
        {
            AdminActionResponsePayload response;
            try
            {
                var payload = Packet.Unpack<SaveProductRequestPayload>(packet.BodyBytes!);
                if (payload == null || string.IsNullOrWhiteSpace(payload.Name) || payload.Price < 0)
                {
                    response = new AdminActionResponsePayload { Success = false, Message = "Tên món hoặc giá tiền không hợp lệ." };
                }
                else
                {
                    bool added = await _productRepository.AddProductAsync(payload);
                    await EmitMenuUpdatedSignal();
                    response = new AdminActionResponsePayload
                    {
                        Success = added,
                        Message = added ? "Thêm món mới vào thực đơn thành công." : "Thêm món thất bại."
                    };
                }
            }
            catch (Exception ex)
            {
                response = new AdminActionResponsePayload { Success = false, Message = $"Lỗi khi thêm món: {ex.Message}" };
            }

            var bytes = Packet.Pack(MessageType.S2C_AddProductResponse, response);
            await PacketStream.WriteAsync(stream, bytes);
        }

        public async Task HandleUpdateProductAsync(NetworkStream stream, Packet packet)
        {
            AdminActionResponsePayload response;
            try
            {
                var payload = Packet.Unpack<SaveProductRequestPayload>(packet.BodyBytes!);
                if (payload == null || payload.Id == Guid.Empty || string.IsNullOrWhiteSpace(payload.Name) || payload.Price < 0)
                {
                    response = new AdminActionResponsePayload { Success = false, Message = "Thông tin món cập nhật không hợp lệ." };
                }
                else
                {
                    bool updated = await _productRepository.UpdateProductAsync(payload);
                    await EmitMenuUpdatedSignal();
                    response = new AdminActionResponsePayload
                    {
                        Success = updated,
                        Message = updated ? "Cập nhật thông tin món thành công." : "Không tìm thấy món cần sửa."
                    };
                }
            }
            catch (Exception ex)
            {
                response = new AdminActionResponsePayload { Success = false, Message = $"Lỗi khi cập nhật món: {ex.Message}" };
            }

            var bytes = Packet.Pack(MessageType.S2C_UpdateProductResponse, response);
            await PacketStream.WriteAsync(stream, bytes);
        }

        public async Task HandleDeleteProductAsync(NetworkStream stream, Packet packet)
        {
            AdminActionResponsePayload response;
            try
            {
                var payload = Packet.Unpack<DeleteProductRequestPayload>(packet.BodyBytes!);
                if (payload == null || payload.Id == Guid.Empty)
                {
                    response = new AdminActionResponsePayload { Success = false, Message = "Mã món cần xóa không hợp lệ." };
                }
                else
                {
                    var result = await _productRepository.DeleteProductAsync(payload.Id);
                    await EmitMenuUpdatedSignal();
                    response = new AdminActionResponsePayload
                    {
                        Success = result.Success,
                        Message = result.Message
                    };
                }
            }
            catch (Exception ex)
            {
                response = new AdminActionResponsePayload { Success = false, Message = $"Lỗi khi xóa món: {ex.Message}" };
            }

            var bytes = Packet.Pack(MessageType.S2C_DeleteProductResponse, response);
            await PacketStream.WriteAsync(stream, bytes);
        }
    }
}