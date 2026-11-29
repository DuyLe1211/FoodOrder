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
        public async Task<bool> LogInAsync(ClientSocket clientSocket, string phoneNumber, string password)
        {
            var payload = new LogInRequestPayload
            {
                PhoneNumber = phoneNumber,
                Password = password
            };

            var request = Packet.Pack<LogInRequestPayload>(MessageType.C2S_LoginRequest, payload);

            var stream = clientSocket.GetStream();

            if (stream == null) return false;

            var tcs = new TaskCompletionSource<Packet>(TaskCreationOptions.RunContinuationsAsynchronously);

            if (!clientSocket.Pending.TryAdd(MessageType.S2C_LoginResponse, tcs)) return false;

            await PacketStream.WriteAsync(stream, request);

            Packet packet = new Packet(MessageType.S2C_LoginResponse);

            try
            {
                packet = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(10));
            }
            catch
            {
                Debug.WriteLine("I'm failed");
                Debug.WriteLine("I'm failed");
                Debug.WriteLine("I'm failed");
                return false;
            }
            finally
            {
                clientSocket.Pending.TryRemove(MessageType.S2C_LoginResponse, out _);
            }

            Debug.WriteLine(Encoding.UTF8.GetString(packet.BodyBytes));
            Debug.WriteLine(Encoding.UTF8.GetString(packet.BodyBytes));
            Debug.WriteLine(Encoding.UTF8.GetString(packet.BodyBytes));

            return true;
        }
    }
}
