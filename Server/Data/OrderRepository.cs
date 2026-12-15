using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Shared.DTOs.Admin;
using Shared.DTOs.Orders;
using Shared.Models;

namespace Server.Data
{
    public class OrderRepository
    {
        public Guid CreateOrder(CreateOrderRequestPayload payload)
        {
            using var conn = DbConnectionFactory.GetConnection();
            conn.Open();

            using var transaction = conn.BeginTransaction();
            try
            {
                Guid userId;
                if (payload.UserId.HasValue && payload.UserId.Value != Guid.Empty)
                {
                    userId = payload.UserId.Value;
                }
                else
                {
                    using var cmdUser = new SqlCommand("SELECT TOP 1 Id FROM Users", conn, transaction);
                    var result = cmdUser.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException("Chưa có tài khoản nào trong bảng Users để gắn cho đơn hàng.");

                    userId = (Guid)result;
                }

                Guid orderId = Guid.NewGuid();
                decimal totalPrice = payload.ShippingFee + payload.Items.Sum(x => x.UnitPrice * x.Quantity);

                string insertOrderSql = @"
                    INSERT INTO Orders (Id, UserId, Status, TotalPrice, Note, ShippingAddress, ReceiverName, ReceiverPhone, CreatedAt)
                    VALUES (@Id, @UserId, @Status, @TotalPrice, @Note, @ShippingAddress, @ReceiverName, @ReceiverPhone, @CreatedAt)";

                using (var cmdOrder = new SqlCommand(insertOrderSql, conn, transaction))
                {
                    cmdOrder.Parameters.AddWithValue("@Id", orderId);
                    cmdOrder.Parameters.AddWithValue("@UserId", userId);
                    cmdOrder.Parameters.AddWithValue("@Status", (int)OrderStatus.Pending);
                    cmdOrder.Parameters.AddWithValue("@TotalPrice", totalPrice);
                    cmdOrder.Parameters.AddWithValue("@Note", string.IsNullOrWhiteSpace(payload.Note) ? DBNull.Value : payload.Note);
                    cmdOrder.Parameters.AddWithValue("@ShippingAddress", payload.DeliveryAddress);
                    cmdOrder.Parameters.AddWithValue("@ReceiverName", payload.CustomerName);
                    cmdOrder.Parameters.AddWithValue("@ReceiverPhone", payload.PhoneNumber);
                    cmdOrder.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                    cmdOrder.ExecuteNonQuery();
                }

                string insertDetailSql = @"
                    INSERT INTO OrderDetails (Id, OrderId, ProductId, Amount, UnitPrice)
                    VALUES (@Id, @OrderId, @ProductId, @Amount, @UnitPrice)";

                foreach (var item in payload.Items)
                {
                    using var cmdDetail = new SqlCommand(insertDetailSql, conn, transaction);
                    cmdDetail.Parameters.AddWithValue("@Id", Guid.NewGuid());
                    cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                    cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                    cmdDetail.Parameters.AddWithValue("@Amount", item.Quantity);
                    cmdDetail.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                    cmdDetail.ExecuteNonQuery();
                }

                transaction.Commit();
                return orderId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public OrderDetailDto? GetOrderDetailById(Guid orderId)
        {
            using var conn = DbConnectionFactory.GetConnection();
            conn.Open();

            OrderDetailDto? detail = null;

            string orderSql = @"
                SELECT Id, Status, TotalPrice, Note, ShippingAddress, ReceiverName, ReceiverPhone, CreatedAt
                FROM Orders
                WHERE Id = @OrderId";

            using (var cmdOrder = new SqlCommand(orderSql, conn))
            {
                cmdOrder.Parameters.AddWithValue("@OrderId", orderId);
                using var reader = cmdOrder.ExecuteReader();
                if (reader.Read())
                {
                    detail = new OrderDetailDto
                    {
                        OrderId = reader.GetGuid(reader.GetOrdinal("Id")),
                        Status = (Shared.Enums.OrderStatus)reader.GetInt32(reader.GetOrdinal("Status")),
                        TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalPrice")),
                        Note = reader.IsDBNull(reader.GetOrdinal("Note")) ? string.Empty : reader.GetString(reader.GetOrdinal("Note")),
                        DeliveryAddress = reader.GetString(reader.GetOrdinal("ShippingAddress")),
                        CustomerName = reader.GetString(reader.GetOrdinal("ReceiverName")),
                        PhoneNumber = reader.GetString(reader.GetOrdinal("ReceiverPhone")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                    };
                }
            }

            if (detail == null) return null;

            string itemsSql = @"
                SELECT od.ProductId, p.Name AS ProductName, od.Amount, od.UnitPrice
                FROM OrderDetails od
                JOIN Products p ON od.ProductId = p.Id
                WHERE od.OrderId = @OrderId";

            using (var cmdItems = new SqlCommand(itemsSql, conn))
            {
                cmdItems.Parameters.AddWithValue("@OrderId", orderId);
                using var reader = cmdItems.ExecuteReader();
                while (reader.Read())
                {
                    detail.Items.Add(new OrderItemDto
                    {
                        ProductId = reader.GetGuid(reader.GetOrdinal("ProductId")),
                        ProductName = reader["ProductName"]?.ToString() ?? string.Empty,
                        Quantity = reader.GetInt32(reader.GetOrdinal("Amount")),
                        UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"))
                    });
                }
            }

            decimal subTotal = detail.Items.Sum(x => x.UnitPrice * x.Quantity);
            detail.ShippingFee = detail.TotalAmount >= subTotal ? detail.TotalAmount - subTotal : 0m;

            return detail;
        }

        public async Task<List<AdminOrderDto>> GetAdminOrdersAsync()
        {
            var orders = new List<AdminOrderDto>();
            using var conn = DbConnectionFactory.GetConnection();
            await conn.OpenAsync();

            var itemsByOrder = new Dictionary<Guid, List<string>>();
            string itemsSql = @"
                SELECT od.OrderId, p.Name AS ProductName, od.Amount
                FROM OrderDetails od
                JOIN Products p ON od.ProductId = p.Id";

            using (var cmdItems = new SqlCommand(itemsSql, conn))
            using (var readerItems = await cmdItems.ExecuteReaderAsync())
            {
                while (await readerItems.ReadAsync())
                {
                    Guid oid = readerItems.GetGuid(readerItems.GetOrdinal("OrderId"));
                    string pName = readerItems["ProductName"]?.ToString() ?? "";
                    int amount = readerItems.GetInt32(readerItems.GetOrdinal("Amount"));

                    if (!itemsByOrder.ContainsKey(oid))
                        itemsByOrder[oid] = new List<string>();

                    itemsByOrder[oid].Add($"{amount}x {pName}");
                }
            }

            string orderSql = @"
                SELECT Id, Status, TotalPrice, Note, ShippingAddress, ReceiverName, ReceiverPhone
                FROM Orders
                ORDER BY CreatedAt DESC";

            using (var cmdOrder = new SqlCommand(orderSql, conn))
            using (var reader = await cmdOrder.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    Guid id = reader.GetGuid(reader.GetOrdinal("Id"));
                    int status = reader.GetInt32(reader.GetOrdinal("Status"));
                    decimal totalPrice = reader.GetDecimal(reader.GetOrdinal("TotalPrice"));
                    string address = reader.GetString(reader.GetOrdinal("ShippingAddress"));
                    string receiverName = reader.GetString(reader.GetOrdinal("ReceiverName"));
                    string receiverPhone = reader.GetString(reader.GetOrdinal("ReceiverPhone"));
                    string note = reader.IsDBNull(reader.GetOrdinal("Note"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("Note"));

                    string dsMon = itemsByOrder.ContainsKey(id) ? string.Join("\r\n", itemsByOrder[id]) : "";
                    if (!string.IsNullOrWhiteSpace(note))
                    {
                        dsMon += (string.IsNullOrEmpty(dsMon) ? "" : "\r\n") + $"[Ghi chú: {note}]";
                    }

                    orders.Add(new AdminOrderDto
                    {
                        Id = id,
                        CustomerInfo = $"{receiverName} ({receiverPhone})",
                        ShippingAddress = address,
                        ItemsSummary = dsMon,
                        Status = status,
                        TotalPrice = totalPrice
                    });
                }
            }

            return orders;
        }

        public async Task<bool> UpdateOrderStatusAsync(Guid orderId, OrderStatus newStatus)
        {
            using var conn = DbConnectionFactory.GetConnection();
            await conn.OpenAsync();

            string query = "UPDATE Orders SET Status = @Status WHERE Id = @OrderId";
            using var command = new SqlCommand(query, conn);
            command.Parameters.AddWithValue("@Status", (int)newStatus);
            command.Parameters.AddWithValue("@OrderId", orderId);

            int rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<List<OrderSummaryDto>> GetOrdersAsync(Guid? userId)
        {
            if (userId == null)
            {
                return new List<OrderSummaryDto>();
            }

            using var conn = DbConnectionFactory.GetConnection();
            await conn.OpenAsync();

            string query = "SELECT Id, CreatedAt, TotalPrice, Status FROM Orders WHERE UserId = @UserId";
            using var command = new SqlCommand(query, conn);
            command.Parameters.AddWithValue("@UserId", userId);

            using var reader = await command.ExecuteReaderAsync();

            var orders = new List<OrderSummaryDto>();

            while (await reader.ReadAsync())
            {
                var order = new OrderSummaryDto();

                order.Id = reader.GetGuid(0);
                order.CreatedAt = reader.GetDateTime(1);
                order.TotalAmount = reader.GetDecimal(2);
                order.Status = (OrderStatus)reader.GetInt32(3);

                orders.Add(order);
            }

            return orders;
        }
    }
}