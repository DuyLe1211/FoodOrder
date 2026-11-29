using Microsoft.Data.SqlClient;
using Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Text;

namespace Server.Data
{
    public class UserRepository
    {
        public async Task<User?> GetByPhoneNumber(string phoneNumber)
        {
            try
            {
                Debug.WriteLine(phoneNumber);
                using var connection = DbConnectionFactory.GetConnection();
                await connection.OpenAsync();

                using var command = new SqlCommand("SELECT PasswordHashed FROM Users WHERE PhoneNumber = @phoneNumber", connection);

                command.Parameters.AddWithValue("@phoneNumber", phoneNumber);

                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync()) return new User
                {
                    PasswordHashed = reader.GetString(0)
                };

                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}
