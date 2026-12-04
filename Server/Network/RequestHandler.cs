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

        public RequestHandler(AuthService authService)
        {
            _authService = authService;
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
            }
        }
    }
}
