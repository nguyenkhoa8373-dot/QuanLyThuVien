using System;
using System.Data.SqlClient;
using System.IO;

namespace QuanLyThuVien.DAL
{
    public class DatabaseHelper
    {
        private static readonly string DefaultConnectionString =
            @"Server=.\SQLEXPRESS;Database=QuanLyThuVienDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string ConnectionString
        {
            get
            {
                string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dbconfig.txt");
                if (File.Exists(configPath))
                {
                    string customConn = File.ReadAllText(configPath).Trim();
                    if (!string.IsNullOrEmpty(customConn))
                        return customConn;
                }
                return DefaultConnectionString;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}