using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Server.Data
{
    public static class DbConnectionFactory
    {
        private static readonly string _connectionString = @"Server=localhost\SQL2025DEV;Database=FoodOrderDb;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5;Command Timeout=8";
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
