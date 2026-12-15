using Server.Data;
using Shared.DTOs.Admin;
using Shared.DTOs.Menu;
using Shared.DTOs.Orders;
using Shared.Protocol;
using System.Net.Sockets;

namespace Server.Services
{
    public class MenuService
    {
        public async Task GetMenuAsync(NetworkStream stream, Packet packet)
        {
            var payload = Packet.Unpack<GetMenuRequestPayload>(packet.BodyBytes);

            var productRepo = new AdminProductRepository();
            List<AdminProductDto> products = await productRepo.GetAllProductsAsync();

            var responsePayload = new GetMenuResponsePayload();
            foreach (var product in products)
            {
                var t = new ProductDto 
                { 
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                };
                responsePayload.Products.Add(t);
            }

            responsePayload.Success = products.Count > 0;

            var response = Packet.Pack<GetMenuResponsePayload>(MessageType.S2C_GetMenuResponse, responsePayload);

            await PacketStream.WriteAsync(stream, response);
        }

        public async Task GetOrdersAsync(NetworkStream stream, Packet packet)
        {
            var payload = Packet.Unpack<GetOrdersRequestPayload>(packet.BodyBytes);

            var orderRepo = new OrderRepository();
            List<OrderSummaryDto> orders = await orderRepo.GetOrdersAsync(payload.UserId);

            var responsePacket = new GetOrdersResponsePayload();

            responsePacket.Success = orders.Count > 0;
            responsePacket.Orders = orders;

            var response = Packet.Pack(MessageType.S2C_GetOrdersResponse, responsePacket);

            await PacketStream.WriteAsync(stream, response);
        }
    }
}
