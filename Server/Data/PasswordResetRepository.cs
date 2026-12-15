using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Server.Data
{
    public class PasswordResetRepository
    {
        public async Task<bool> EmailExistsAsync(string email)
        {
            using var conn = DbConnectionFactory.GetConnection();
            await conn.OpenAsync();

            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Users WHERE Email = @email", conn);
            cmd.Parameters.AddWithValue("@email", email);

            return (int)(await cmd.ExecuteScalarAsync())! > 0;
        }

        public async Task<bool> UpdatePasswordAsync(string email, string passwordHashed, string salt)
        {
            using var conn = DbConnectionFactory.GetConnection();
            await conn.OpenAsync();

            using var cmd = new SqlCommand(
                "UPDATE Users SET PasswordHashed = @hash, Salt = @salt WHERE Email = @email", conn);
            cmd.Parameters.AddWithValue("@hash", passwordHashed);
            cmd.Parameters.AddWithValue("@salt", salt);
            cmd.Parameters.AddWithValue("@email", email);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
