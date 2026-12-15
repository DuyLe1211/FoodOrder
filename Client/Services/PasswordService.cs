using System;
using System.Threading.Tasks;
using Client.Network;
using Shared.DTOs.Auth;
using Shared.Protocol;

namespace Client.Services
{
    public class PasswordService
    {
        private readonly ClientSocket _clientSocket;

        public PasswordService(ClientSocket clientSocket)
        {
            _clientSocket = clientSocket;
        }

        public Task<PasswordActionResponsePayload?> RequestCodeAsync(string email) =>
            SendAsync(MessageType.C2S_ForgotPasswordRequest, MessageType.S2C_ForgotPasswordResponse,
                new ForgotPasswordRequestPayload { Email = email });

        public Task<PasswordActionResponsePayload?> ResetAsync(string email, string code, string newPassword) =>
            SendAsync(MessageType.C2S_ResetPasswordRequest, MessageType.S2C_ResetPasswordResponse,
                new ResetPasswordRequestPayload { Email = email, Code = code, NewPassword = newPassword });

        private async Task<PasswordActionResponsePayload?> SendAsync<T>(MessageType requestType, MessageType responseType, T payload)
        {
            var stream = _clientSocket.GetStream();
            if (stream == null) return null;

            var tcs = new TaskCompletionSource<Packet>(TaskCreationOptions.RunContinuationsAsynchronously);
            if (!_clientSocket.Pending.TryAdd(responseType, tcs)) return null;

            try
            {
                if (!await PacketStream.WriteAsync(stream, Packet.Pack(requestType, payload))) return null;
                var packet = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(10));
                return Packet.Unpack<PasswordActionResponsePayload>(packet.BodyBytes!);
            }
            catch (TimeoutException)
            {
                return null;
            }
            finally
            {
                _clientSocket.Pending.TryRemove(responseType, out _);
            }
        }
    }
}
