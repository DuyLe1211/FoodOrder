using System;
using System.Threading;
using System.Threading.Tasks;
using Client.Network;
using Shared.DTOs.Orders;
using Shared.Models;
using Shared.Protocol;

namespace Client.Services
{
    public class CustomerOrdersRequestPayload : GetOrdersRequestPayload
    {
        public Guid? UserId { get; set; }
    }

    public class CustomerService
    {
        private readonly ClientSocket _clientSocket;

        public CustomerService(ClientSocket clientSocket)
        {
            _clientSocket = clientSocket ?? throw new ArgumentNullException(nameof(clientSocket));
        }

        public Task<GetOrdersResponsePayload?> GetOrdersByUserAsync(
            User user,
            CancellationToken cancellationToken = default)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            return GetOrdersByUserAsync(user.Id, cancellationToken);
        }

        public async Task<GetOrdersResponsePayload?> GetOrdersByUserAsync(
            Guid? userId,
            CancellationToken cancellationToken = default)
        {
            var stream = _clientSocket.GetStream();
            if (stream == null) return null;

            var payload = new CustomerOrdersRequestPayload
            {
                UserId = userId
            };

            var request = Packet.Pack(MessageType.C2S_GetOrdersRequest, payload);
            var tcs = new TaskCompletionSource<Packet>(TaskCreationOptions.RunContinuationsAsynchronously);
            var responseType = MessageType.S2C_GetOrdersResponse;

            if (!_clientSocket.Pending.TryAdd(responseType, tcs))
                return null;

            try
            {
                if (!await PacketStream.WriteAsync(stream, request))
                    return null;

                var packet = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
                if (packet.BodyBytes == null || packet.BodyBytes.Length == 0)
                    return null;

                return Packet.Unpack<GetOrdersResponsePayload>(packet.BodyBytes);
            }
            catch (TimeoutException)
            {
                return null;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch (Exception)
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
