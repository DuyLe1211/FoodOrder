using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Shared.DTOs.Admin;

namespace Server.Data
{
    public class AdminProductRepository
    {
        public async Task<List<AdminCustomerDto>> GetAllCustomersAsync()
        {
            var list = new List<AdminCustomerDto>();
            using var conn = DbConnectionFactory.GetConnection();
            await conn.OpenAsync();

            string sql = "SELECT Id, Name, PhoneNumber, Email FROM Users WHERE Role = 1 ORDER BY Name ASC";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new AdminCustomerDto
                {
                    Id = reader.GetGuid(reader.GetOrdinal("Id")),
                    FullName = reader.IsDBNull(reader.GetOrdinal("Name"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("Name")),
                    PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("Email"))
                });
            }
            return list;
        }
        public async Task<List<AdminProductDto>> GetAllProductsAsync()
        {
            var list = new List<AdminProductDto>();
            using var conn = DbConnectionFactory.GetConnection();
            await conn.OpenAsync();

            string sql = "SELECT Id, Name, Description, Price, ImagePath FROM Products ORDER BY Name ASC";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new AdminProductDto
                {
                    Id = reader.GetGuid(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("Description")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    ImagePath = reader.IsDBNull(reader.GetOrdinal("ImagePath"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("ImagePath"))
                });
            }
            return list;
        }

        public async Task<bool> AddProductAsync(SaveProductRequestPayload payload)
        {
            using var conn = DbConnectionFactory.GetConnection();
            await conn.OpenAsync();

            string sql = @"
                INSERT INTO Products (Id, Name, Description, Price, ImagePath)
                VALUES (@Id, @Name, @Description, @Price, @ImagePath)";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@Name", payload.Name.Trim());
            cmd.Parameters.AddWithValue("@Description",
                string.IsNullOrWhiteSpace(payload.Description) ? DBNull.Value : payload.Description.Trim());
            cmd.Parameters.AddWithValue("@Price", payload.Price);
            cmd.Parameters.AddWithValue("@ImagePath",
                string.IsNullOrWhiteSpace(payload.ImagePath) ? DBNull.Value : payload.ImagePath.Trim());

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateProductAsync(SaveProductRequestPayload payload)
        {
            using var conn = DbConnectionFactory.GetConnection();
            await conn.OpenAsync();

            string sql = @"
                UPDATE Products
                SET Name = @Name, Description = @Description, Price = @Price, ImagePath = @ImagePath
                WHERE Id = @Id";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", payload.Id);
            cmd.Parameters.AddWithValue("@Name", payload.Name.Trim());
            cmd.Parameters.AddWithValue("@Description",
                string.IsNullOrWhiteSpace(payload.Description) ? DBNull.Value : payload.Description.Trim());
            cmd.Parameters.AddWithValue("@Price", payload.Price);
            cmd.Parameters.AddWithValue("@ImagePath",
                string.IsNullOrWhiteSpace(payload.ImagePath) ? DBNull.Value : payload.ImagePath.Trim());

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<(bool Success, string Message)> DeleteProductAsync(Guid productId)
        {
            try
            {
                using var conn = DbConnectionFactory.GetConnection();
                await conn.OpenAsync();

                string sql = "DELETE FROM Products WHERE Id = @Id";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", productId);

                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0
                    ? (true, "Đã xóa món khỏi thực đơn.")
                    : (false, "Không tìm thấy món cần xóa.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return (false, "Không thể xóa món này vì đã có khách từng đặt trong lịch sử đơn hàng!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi SQL khi xóa món: {ex.Message}");
            }
        }
    }
}