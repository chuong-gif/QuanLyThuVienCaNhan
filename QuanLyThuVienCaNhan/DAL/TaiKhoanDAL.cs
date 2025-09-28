using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DTO;
using System.Data.SqlClient;


namespace QuanLyThuVienCaNhan.DAL
{
    public class TaiKhoanDAL
    {
        public TaiKhoanDTO GetTaiKhoan(string tenDangNhap, string matKhau)
        {
            TaiKhoanDTO tk = null;
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                // Lưu ý: Trong thực tế, Mật khẩu phải được HASH.
                // Ở đây tạm thời so sánh trực tiếp để đơn giản hóa.
                string query = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @tdn AND MatKhau = @mk";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tdn", tenDangNhap);
                cmd.Parameters.AddWithValue("@mk", matKhau);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    tk = new TaiKhoanDTO
                    {
                        MaTaiKhoan = reader.GetInt32(0),
                        TenDangNhap = reader.GetString(1),
                        // Không lấy mật khẩu ra
                        HoTen = reader.GetString(3),
                        Quyen = reader.GetString(4)
                    };
                }
            }
            return tk;
        }
    }
}
