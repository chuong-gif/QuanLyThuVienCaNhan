using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DTO;
using System.Data.SqlClient;

namespace QuanLyThuVienCaNhan.DAL
{
    public class SachDAL
    {
        public List<SachDTO> GetAllSach(string keyword, int maChuDe, string trangThai)
        {
            var listSach = new List<SachDTO>();
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var conditions = new List<string>();
                string query = @"SELECT s.MaSach, s.TenSach, s.NamXuatBan, s.TrangThai, s.AnhBia, t.TenTacGia, c.TenChuDe, s.MaTacGia, s.MaChuDe
                                 FROM Sach s
                                 JOIN TacGia t ON s.MaTacGia = t.MaTacGia
                                 JOIN ChuDe c ON s.MaChuDe = c.MaChuDe";

                var cmd = new SqlCommand();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    conditions.Add("(s.TenSach LIKE @Keyword OR t.TenTacGia LIKE @Keyword)");
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                }

                if (maChuDe > 0)
                {
                    conditions.Add("s.MaChuDe = @MaChuDe");
                    cmd.Parameters.AddWithValue("@MaChuDe", maChuDe);
                }

                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                {
                    conditions.Add("s.TrangThai = @TrangThai");
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                }

                if (conditions.Any())
                {
                    query += " WHERE " + string.Join(" AND ", conditions);
                }

                cmd.CommandText = query;
                cmd.Connection = conn;

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var sach = new SachDTO
                        {
                            MaSach = reader.GetInt32(reader.GetOrdinal("MaSach")),
                            TenSach = reader.GetString(reader.GetOrdinal("TenSach")),
                            NamXuatBan = reader.IsDBNull(reader.GetOrdinal("NamXuatBan")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NamXuatBan")),
                            TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                            AnhBia = reader.IsDBNull(reader.GetOrdinal("AnhBia")) ? null : (byte[])reader["AnhBia"],
                            TenTacGia = reader.GetString(reader.GetOrdinal("TenTacGia")),
                            TenChuDe = reader.GetString(reader.GetOrdinal("TenChuDe")),
                            MaTacGia = reader.GetInt32(reader.GetOrdinal("MaTacGia")),
                            MaChuDe = reader.GetInt32(reader.GetOrdinal("MaChuDe"))
                        };
                        listSach.Add(sach);
                    }
                }
            }
            return listSach;
        }
        public bool ThemSach(SachDTO sach)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                // Lưu ý: sach.MaTacGia và sach.MaChuDe phải được truyền từ BLL
                string query = "INSERT INTO Sach(TenSach, MaTacGia, MaChuDe, NamXuatBan, AnhBia, TrangThai) VALUES (@TenSach, @MaTacGia, @MaChuDe, @NamXuatBan, @AnhBia, N'Có sẵn')";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenSach", sach.TenSach);
                cmd.Parameters.AddWithValue("@MaTacGia", sach.MaTacGia); // Cần thêm MaTacGia vào DTO
                cmd.Parameters.AddWithValue("@MaChuDe", sach.MaChuDe);   // Cần thêm MaChuDe vào DTO
                cmd.Parameters.AddWithValue("@NamXuatBan", (object)sach.NamXuatBan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AnhBia", (object)sach.AnhBia ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public SachDTO GetSachById(int maSach)
        {
            SachDTO sach = null;
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = @"SELECT s.*, t.TenTacGia, c.TenChuDe 
                         FROM Sach s
                         JOIN TacGia t ON s.MaTacGia = t.MaTacGia
                         JOIN ChuDe c ON s.MaChuDe = c.MaChuDe
                         WHERE s.MaSach = @MaSach";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSach", maSach);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        sach = new SachDTO
                        {
                            MaSach = reader.GetInt32(reader.GetOrdinal("MaSach")),
                            TenSach = reader.GetString(reader.GetOrdinal("TenSach")),
                            MaTacGia = reader.GetInt32(reader.GetOrdinal("MaTacGia")),
                            MaChuDe = reader.GetInt32(reader.GetOrdinal("MaChuDe")),
                            NamXuatBan = reader.IsDBNull(reader.GetOrdinal("NamXuatBan")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NamXuatBan")),
                            TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                            AnhBia = reader.IsDBNull(reader.GetOrdinal("AnhBia")) ? null : (byte[])reader["AnhBia"],
                            TenTacGia = reader.GetString(reader.GetOrdinal("TenTacGia")),
                            TenChuDe = reader.GetString(reader.GetOrdinal("TenChuDe"))
                        };
                    }
                }
            }
            return sach;
        }

        public bool XoaSach(int maSach)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                // Cần xóa các record mượn trả liên quan trước khi xóa sách
                string queryMuonTra = "DELETE FROM MuonTra WHERE MaSach = @MaSach";
                var cmdMuonTra = new SqlCommand(queryMuonTra, conn);
                cmdMuonTra.Parameters.AddWithValue("@MaSach", maSach);
                cmdMuonTra.ExecuteNonQuery();

                // Xóa sách
                string querySach = "DELETE FROM Sach WHERE MaSach = @MaSach";
                var cmdSach = new SqlCommand(querySach, conn);
                cmdSach.Parameters.AddWithValue("@MaSach", maSach);
                return cmdSach.ExecuteNonQuery() > 0;
            }
        }
        // ... (bên trong class SachDAL)

        // ... (bên trong class SachDAL)

        public bool SuaSach(SachDTO sach)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE Sach 
                         SET TenSach = @TenSach, 
                             MaTacGia = @MaTacGia, 
                             MaChuDe = @MaChuDe, 
                             NamXuatBan = @NamXuatBan, 
                             AnhBia = @AnhBia
                         WHERE MaSach = @MaSach";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenSach", sach.TenSach);
                cmd.Parameters.AddWithValue("@MaTacGia", sach.MaTacGia);
                cmd.Parameters.AddWithValue("@MaChuDe", sach.MaChuDe);
                cmd.Parameters.AddWithValue("@NamXuatBan", (object)sach.NamXuatBan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AnhBia", (object)sach.AnhBia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaSach", sach.MaSach);

                // ExecuteNonQuery() trả về số dòng bị ảnh hưởng
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        // ... (bên trong class SachDAL)
        public void UpdateTrangThai(int maSach, string trangThaiMoi)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Sach SET TrangThai = @TrangThai WHERE MaSach = @MaSach";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TrangThai", trangThaiMoi);
                cmd.Parameters.AddWithValue("@MaSach", maSach);
                cmd.ExecuteNonQuery();
            }
        }
        public List<SachDTO> GetSachCoSan()
        {
            var list = new List<SachDTO>();
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT MaSach, TenSach FROM Sach WHERE TrangThai = N'Có sẵn'";
                var cmd = new SqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SachDTO { MaSach = reader.GetInt32(0), TenSach = reader.GetString(1) });
                    }
                }
            }
            return list;
        }

    }
}
