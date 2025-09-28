using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DTO;
using System.Data.SqlClient;

namespace QuanLyThuVienCaNhan.DAL
{
    public class TacGiaDAL
    {
        public List<TacGiaDTO> GetAllTacGia()
        {
            List<TacGiaDTO> listTacGia = new List<TacGiaDTO>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT MaTacGia, TenTacGia FROM TacGia";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    TacGiaDTO tacGia = new TacGiaDTO
                    {
                        MaTacGia = reader.GetInt32(0),
                        TenTacGia = reader.GetString(1)
                    };
                    listTacGia.Add(tacGia);
                }
            }
            return listTacGia;
        }

        public bool ThemTacGia(TacGiaDTO tacGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO TacGia (TenTacGia) VALUES (@TenTacGia)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenTacGia", tacGia.TenTacGia);
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool SuaTacGia(TacGiaDTO tacGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "UPDATE TacGia SET TenTacGia = @TenTacGia WHERE MaTacGia = @MaTacGia";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenTacGia", tacGia.TenTacGia);
                cmd.Parameters.AddWithValue("@MaTacGia", tacGia.MaTacGia);
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool XoaTacGia(int maTacGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM TacGia WHERE MaTacGia = @MaTacGia";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTacGia", maTacGia);
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        // ... (bên trong class TacGiaDAL)

        public int FindOrAddAuthor(string tenTacGia)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                // Bước 1: Thử tìm tác giả trước
                string findQuery = "SELECT MaTacGia FROM TacGia WHERE TenTacGia = @TenTacGia";
                var findCmd = new SqlCommand(findQuery, conn);
                findCmd.Parameters.AddWithValue("@TenTacGia", tenTacGia);

                object result = findCmd.ExecuteScalar();

                // Nếu tìm thấy, trả về MaTacGia
                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
                else // Nếu không tìm thấy
                {
                    // Bước 2: Thêm tác giả mới và lấy MaTacGia vừa thêm
                    string addQuery = "INSERT INTO TacGia (TenTacGia) OUTPUT INSERTED.MaTacGia VALUES (@TenTacGia)";
                    var addCmd = new SqlCommand(addQuery, conn);
                    addCmd.Parameters.AddWithValue("@TenTacGia", tenTacGia);

                    int newAuthorId = (int)addCmd.ExecuteScalar();
                    return newAuthorId;
                }
            }
        }
    }
}
