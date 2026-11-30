using Microsoft.Data.SqlClient;
using Shared.Models;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Server.Data
{
    public class OrderRepository
    {
        // Lấy danh sách đơn hàng để hiển thị lên bảng của quán
        // (Lưu ý: Khi có file .sql của nhóm, chỉ cần đối chiếu lại tên cột trong câu SELECT này)
        public async Task<DataTable> GetAllOrdersAsync()
        {
            var table = new DataTable();
            try
            {
                using var connection = DbConnectionFactory.GetConnection();
                await connection.OpenAsync();

                string query = "SELECT * FROM Orders";
                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                table.Load(reader);
            }
            catch
            {
                // Trả về bảng rỗng nếu chưa có DB hoặc lỗi kết nối
            }
            return table;
        }

        // Cập nhật trạng thái đơn hàng (cột Status lưu số nguyên từ enum OrderStatus)
        public async Task<bool> UpdateOrderStatusAsync(Guid orderId, OrderStatus newStatus)
        {
            try
            {
                using var connection = DbConnectionFactory.GetConnection();
                await connection.OpenAsync();

                string query = "UPDATE Orders SET Status = @status WHERE Id = @id";
                using var command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@status", (int)newStatus);
                command.Parameters.AddWithValue("@id", orderId);

                int rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}