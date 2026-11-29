using Server.Data;
using Server.Network;
using Shared.DTOs.Auth;
using Shared.Models;
using Shared.Protocol;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;

namespace Server.Services
{
    public class AuthService
    {
        public async Task<bool> LogInAsync(NetworkStream stream, Packet packet)
        {
            if (packet.BodyBytes == null) return false;

            var payload = Packet.Unpack<LogInRequestPayload>(packet.BodyBytes);

            if (payload == null) return false;

            var userRepo = new UserRepository();
            User? user = await userRepo.GetByPhoneNumber(payload.PhoneNumber);

            if (user == null) return false;

            var responsePayload = new LogInResponsePayload();

            if (user.PasswordHashed != payload.Password)
            {
                responsePayload.Message = "Sai Mat Khau";
            } 
            else
            {
                responsePayload.Success = true;
                responsePayload.User = user;
            }

            var response = Packet.Pack<LogInResponsePayload>(MessageType.S2C_LoginResponse, responsePayload);

            return await PacketStream.WriteAsync(stream, response);
        }
    }
}
