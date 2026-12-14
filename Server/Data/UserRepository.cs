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

                using var command = new SqlCommand("SELECT Id, Name, Email, PasswordHashed, Salt, Role FROM Users WHERE PhoneNumber = @phoneNumber", connection);

                command.Parameters.AddWithValue("@phoneNumber", phoneNumber);

                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync()) return new User
                {
                    Id = reader.GetGuid(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    PasswordHashed = reader.GetString(3),
                    Salt = reader.GetString(4),
                    Role = reader.GetInt32(5)
                };

                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> InsertNewCustomer(string phoneNumber, string passwordHashed, string salt, string name, string email)
        {
            try
            {
                using var connection = DbConnectionFactory.GetConnection();
                await connection.OpenAsync();

                using var command = new SqlCommand("INSERT INTO Users (Name, PhoneNumber, Email, PasswordHashed, Salt, Role) VALUES (@name, @phoneNumber, @email, @passwordHashed, @salt, 1)", connection);

                command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                command.Parameters.AddWithValue("@passwordHashed", passwordHashed);
                command.Parameters.AddWithValue("@salt", salt);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@email", email);

                var rows = await command.ExecuteNonQueryAsync();

                if (rows == 0) return false;
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
