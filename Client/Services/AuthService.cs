using Client.Network;
using Shared.DTOs.Auth;
using Shared.Protocol;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;

namespace Client.Services
{
    public class AuthService
    {
        public async Task<LogInResponsePayload?> LogInAsync(ClientSocket clientSocket, string phoneNumber, string password)
        {
            var payload = new LogInRequestPayload
            {
                PhoneNumber = phoneNumber,
                Password = password
            };

            var request = Packet.Pack<LogInRequestPayload>(MessageType.C2S_LoginRequest, payload);

            var stream = clientSocket.GetStream();

            if (stream == null) return null;

            var tcs = new TaskCompletionSource<Packet>(TaskCreationOptions.RunContinuationsAsynchronously);

            if (!clientSocket.Pending.TryAdd(MessageType.S2C_LoginResponse, tcs)) return null;

            await PacketStream.WriteAsync(stream, request);

            Packet packet = new Packet(MessageType.S2C_LoginResponse);

            try
            {
                packet = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(10));
            }
            catch
            {
                return null;
            }
            finally
            {
                clientSocket.Pending.TryRemove(MessageType.S2C_LoginResponse, out _);
            }

            return Packet.Unpack<LogInResponsePayload>(packet.BodyBytes);
        }

        public async Task<bool> RegisterAsync(ClientSocket clientSocket, string phoneNumber, string password, string name, string email)
        {
            var payload = new RegisterRequestPayload
            {
                PhoneNumber = phoneNumber,
                Password = password,
                Name = name,
                Email = email
            };

            var request = Packet.Pack<RegisterRequestPayload>(MessageType.C2S_RegisterRequest, payload);

            var stream = clientSocket.GetStream();

            if (stream == null) return false;

            var tcs = new TaskCompletionSource<Packet>(TaskCreationOptions.RunContinuationsAsynchronously);

            if (!clientSocket.Pending.TryAdd(MessageType.S2C_RegisterResponse, tcs)) return false;

            await PacketStream.WriteAsync(stream, request);

            Packet packet = new Packet(MessageType.S2C_RegisterResponse);

            try
            {
                packet = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(10));
            }
            catch
            {
                return false;
            }
            finally
            {
                clientSocket.Pending.TryRemove(MessageType.S2C_RegisterResponse, out _);
            }

            if (packet.BodyBytes == null) return false;
            var body = Packet.Unpack<RegisterResponsePayload>(packet.BodyBytes);

            return body.Success;
        }
    }
}
