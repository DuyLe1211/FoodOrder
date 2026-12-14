using System;
using System.Threading.Tasks;
using Client.Network;
using Shared.DTOs.Orders;
using Shared.Protocol;

namespace Client.Services
{
    public class OrderService
    {
        private readonly ClientSocket _clientSocket;

        public OrderService(ClientSocket clientSocket)
        {
            _clientSocket = clientSocket;
        }

        public async Task<GetOrdersResponsePayload?> GetMyOrdersAsync(Guid? userId)
        {
            var payload = new GetOrdersRequestPayload
            {
                UserId = userId
            };
            var request = Packet.Pack(MessageType.C2S_GetOrdersRequest, payload);
            var stream = _clientSocket.GetStream();
            if (stream == null) return null;

            var tcs = new TaskCompletionSource<Packet>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            var responseType = MessageType.S2C_GetOrdersResponse;
            if (!_clientSocket.Pending.TryAdd(responseType, tcs)) return null;

            try
            {
                if (!await PacketStream.WriteAsync(stream, request)) return null;
                var packet = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(10));
                return Packet.Unpack<GetOrdersResponsePayload>(packet.BodyBytes!);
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

        public async Task<CreateOrderResponsePayload?> CreateOrderAsync(CreateOrderRequestPayload payload)
        {
            var request = Packet.Pack(MessageType.C2S_CreateOrderRequest, payload);
            var stream = _clientSocket.GetStream();
            if (stream == null) return null;

            var tcs = new TaskCompletionSource<Packet>(TaskCreationOptions.RunContinuationsAsynchronously);
            var responseType = MessageType.S2C_CreateOrderResponse;

            if (!_clientSocket.Pending.TryAdd(responseType, tcs))
                return null;

            try
            {
                if (!await PacketStream.WriteAsync(stream, request))
                    return null;

                var packet = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(10));
                return Packet.Unpack<CreateOrderResponsePayload>(packet.BodyBytes!);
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

        public async Task<GetOrderDetailResponsePayload?> GetOrderDetailAsync(Guid orderId)
        {
            var payload = new GetOrderDetailRequestPayload { OrderId = orderId };
            var request = Packet.Pack(MessageType.C2S_GetOrderDetailRequest, payload);
            var stream = _clientSocket.GetStream();
            if (stream == null) return null;

            var tcs = new TaskCompletionSource<Packet>(TaskCreationOptions.RunContinuationsAsynchronously);
            var responseType = MessageType.S2C_GetOrderDetailResponse;

            if (!_clientSocket.Pending.TryAdd(responseType, tcs))
                return null;

            try
            {
                if (!await PacketStream.WriteAsync(stream, request))
                    return null;

                var packet = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(10));
                return Packet.Unpack<GetOrderDetailResponsePayload>(packet.BodyBytes!);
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