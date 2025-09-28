using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace QuanLyThuVienCaNhan.DAL
{
    public class DBConnection
    {
        // Thay đổi chuỗi kết nối này cho phù hợp với SQL Server của bạn
        // Data Source: Tên Server của bạn
        // Initial Catalog: Tên Database (QuanLyThuVienCaNhan)
        // User ID & Password: Nếu bạn dùng SQL Server Authentication
        // Integrated Security=True: Nếu bạn dùng Windows Authentication
        private static readonly string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyThuVienCaNhan;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
