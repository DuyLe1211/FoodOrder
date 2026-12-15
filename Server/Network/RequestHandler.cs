using Server.Services;
using Shared.Protocol;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Server.Network
{
    public class RequestHandler
    {
        private AuthService _authService;
        private OrderService _orderService;
        private MenuService _menuService;
        private readonly PasswordResetService _passwordResetService = new();

        public RequestHandler(AuthService authService, OrderService orderService, MenuService menuService)
        {
            _authService = authService;
            _orderService = orderService;
            _menuService = menuService;
        }

        public async Task SwitchAsync(NetworkStream stream, Packet packet)
        {
            try
            {
                switch (packet.Type)
                {
                    case MessageType.C2S_LoginRequest:
                        await _authService.LogInAsync(stream, packet);
                        break;
                    case MessageType.C2S_RegisterRequest:
                        await _authService.RegisterAsync(stream, packet);
                        break;
                    case MessageType.C2S_ForgotPasswordRequest:
                        await _passwordResetService.HandleForgotPasswordAsync(stream, packet);
                        break;

                    case MessageType.C2S_ResetPasswordRequest:
                        await _passwordResetService.HandleResetPasswordAsync(stream, packet);
                        break;
                    case MessageType.C2S_GetMenuRequest:
                        await _menuService.GetMenuAsync(stream, packet);
                        break;

                    case MessageType.C2S_GetOrdersRequest:
                        await _menuService.GetOrdersAsync(stream, packet);
                        break;

                    case MessageType.C2S_CreateOrderRequest:
                        await _orderService.HandleCreateOrderAsync(stream, packet);
                        break;

                    case MessageType.C2S_GetOrderDetailRequest:
                        await _orderService.HandleGetOrderDetailAsync(stream, packet);
                        break;

                    case MessageType.C2S_GetAdminOrdersRequest:
                        await _orderService.HandleGetAdminOrdersAsync(stream);
                        break;
                    case MessageType.C2S_UpdateOrderStatusRequest:
                        await _orderService.HandleUpdateOrderStatusAsync(stream, packet);
                        break;
                    case MessageType.C2S_GetAdminProductsRequest:
                        await _orderService.HandleGetAdminProductsAsync(stream);
                        break;
                    case MessageType.C2S_AddProductRequest:
                        await _orderService.HandleAddProductAsync(stream, packet);
                        break;
                    case MessageType.C2S_UpdateProductRequest:
                        await _orderService.HandleUpdateProductAsync(stream, packet);
                        break;
                    case MessageType.C2S_DeleteProductRequest:
                        await _orderService.HandleDeleteProductAsync(stream, packet);
                        break;
                    case MessageType.C2S_GetAdminCustomersRequest:
                        await _orderService.HandleGetAdminCustomersAsync(stream);
                        break;
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                var responseType = (MessageType)((short)packet.Type + 1000);
                await PacketStream.WriteAsync(stream, Packet.Pack(responseType, new { Success = false, Message = "Lỗi server không thể kết nối tới database!" }));
            }
        }
    }
}