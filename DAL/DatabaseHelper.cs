    using System;
using System.Configuration;
using System.Data.SqlClient;

namespace CSFEnrollmentSystem.DAL
{
    public static class DatabaseHelper
    {
        private static readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["CSFDatabase"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static SqlConnection OpenConnection()
        {
            var conn = GetConnection();
            conn.Open();
            return conn;
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = null;
            try
            {
                using (var conn = OpenConnection())
                    return conn.State == System.Data.ConnectionState.Open;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
