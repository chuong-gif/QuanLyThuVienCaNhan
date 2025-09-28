using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DTO;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVienCaNhan.DAL
{
    public class ChuDeDAL
    {
        // Phương thức lấy tất cả chủ đề từ CSDL
        public List<ChuDeDTO> GetAllChuDe()
        {
            List<ChuDeDTO> listChuDe = new List<ChuDeDTO>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT MaChuDe, TenChuDe FROM ChuDe";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ChuDeDTO chuDe = new ChuDeDTO
                    {
                        MaChuDe = reader.GetInt32(0),
                        TenChuDe = reader.GetString(1)
                    };
                    listChuDe.Add(chuDe);
                }
                conn.Close();
            }
            return listChuDe;
        }

        // Phương thức thêm một chủ đề mới
        public bool ThemChuDe(ChuDeDTO chuDe)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO ChuDe (TenChuDe) VALUES (@TenChuDe)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenChuDe", chuDe.TenChuDe);

                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();
                return rowsAffected > 0;
            }
        }

        // Phương thức sửa một chủ đề
        public bool SuaChuDe(ChuDeDTO chuDe)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "UPDATE ChuDe SET TenChuDe = @TenChuDe WHERE MaChuDe = @MaChuDe";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenChuDe", chuDe.TenChuDe);
                cmd.Parameters.AddWithValue("@MaChuDe", chuDe.MaChuDe);

                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();
                return rowsAffected > 0;
            }
        }

        // Phương thức xóa một chủ đề
        public bool XoaChuDe(int maChuDe)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                // Lưu ý: Cần xử lý trường hợp chủ đề đang được sách sử dụng (sẽ làm ở BLL)
                string query = "DELETE FROM ChuDe WHERE MaChuDe = @MaChuDe";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaChuDe", maChuDe);

                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();
                return rowsAffected > 0;
            }
        }
    }
}
