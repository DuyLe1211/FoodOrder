using System;
using System.Threading.Tasks;
using Client.Network;
using Shared.DTOs.Menu;
using Shared.Protocol;

namespace Client.Services
{
    public class MenuService
    {
        private readonly ClientSocket _clientSocket;

        public MenuService(ClientSocket clientSocket)
        {
            _clientSocket = clientSocket;
        }

        public async Task<GetMenuResponsePayload?> GetMenuAsync()
        {
            var payload = new GetMenuRequestPayload();
            var request = Packet.Pack(MessageType.C2S_GetMenuRequest, payload);
            var stream = _clientSocket.GetStream();
            if (stream == null) return null;

            var tcs = new TaskCompletionSource<Packet>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            var type = MessageType.S2C_GetMenuResponse;
            if (!_clientSocket.Pending.TryAdd(type, tcs)) return null;

            try
            {
                if (!await PacketStream.WriteAsync(stream, request)) return null;
                var packet = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(10));
                return Packet.Unpack<GetMenuResponsePayload>(packet.BodyBytes!);
            }
            catch (TimeoutException)
            {
                return null;
            }
            finally
            {
                _clientSocket.Pending.TryRemove(type, out _);
            }
        }
    }
}