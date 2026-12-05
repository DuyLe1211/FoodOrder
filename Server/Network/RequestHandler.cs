using Server.Services;
using Shared.Protocol;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;

namespace Server.Network
{
    public class RequestHandler
    {
        private AuthService _authService;
        private OrderService _orderService;

        public RequestHandler(AuthService authService, OrderService orderService)
        {
            _authService = authService;
            _orderService = orderService;
        }

        public async Task SwitchAsync(NetworkStream stream, Packet packet)
        {
            switch (packet.Type)
            {
                case MessageType.C2S_LoginRequest:
                    await _authService.LogInAsync(stream, packet);
                    break;
                case MessageType.C2S_RegisterRequest:
                    await _authService.RegisterAsync(stream, packet);
                    break;

                case MessageType.C2S_CreateOrderRequest:
                    await _orderService.HandleCreateOrderAsync(stream, packet);
                    break;

                case MessageType.C2S_GetOrderDetailRequest:
                    await _orderService.HandleGetOrderDetailAsync(stream, packet);
                    break;
            }
        }
    }
}