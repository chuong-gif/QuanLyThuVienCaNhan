using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DTO;
using System.Data.SqlClient;

namespace QuanLyThuVienCaNhan.DAL
{
    public class MuonTraDAL
    {
        public List<MuonTraDTO> GetSachDangMuon()
        {
            var list = new List<MuonTraDTO>();
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = @"SELECT mt.*, s.TenSach 
                                 FROM MuonTra mt 
                                 JOIN Sach s ON mt.MaSach = s.MaSach 
                                 WHERE mt.TrangThaiMuon = N'Đang mượn'
                                 ORDER BY mt.NgayHenTra ASC";
                var cmd = new SqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var muon = new MuonTraDTO
                        {
                            MaMuonTra = reader.GetInt32(reader.GetOrdinal("MaMuonTra")),
                            MaSach = reader.GetInt32(reader.GetOrdinal("MaSach")),
                            NguoiMuon = reader.GetString(reader.GetOrdinal("NguoiMuon")),
                            NgayMuon = reader.GetDateTime(reader.GetOrdinal("NgayMuon")),
                            NgayHenTra = reader.GetDateTime(reader.GetOrdinal("NgayHenTra")),
                            TrangThaiMuon = reader.GetString(reader.GetOrdinal("TrangThaiMuon")),
                            TenSach = reader.GetString(reader.GetOrdinal("TenSach"))
                        };
                        list.Add(muon);
                    }
                }
            }
            return list;
        }

        public List<MuonTraDTO> GetLichSu()
        {
            var list = new List<MuonTraDTO>();
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = @"SELECT mt.*, s.TenSach 
                                 FROM MuonTra mt 
                                 JOIN Sach s ON mt.MaSach = s.MaSach 
                                 WHERE mt.TrangThaiMuon != N'Đang mượn'
                                 ORDER BY mt.NgayTraThucTe DESC";
                var cmd = new SqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var muon = new MuonTraDTO
                        {
                            MaMuonTra = reader.GetInt32(reader.GetOrdinal("MaMuonTra")),
                            MaSach = reader.GetInt32(reader.GetOrdinal("MaSach")),
                            NguoiMuon = reader.GetString(reader.GetOrdinal("NguoiMuon")),
                            NgayMuon = reader.GetDateTime(reader.GetOrdinal("NgayMuon")),
                            NgayHenTra = reader.GetDateTime(reader.GetOrdinal("NgayHenTra")),
                            NgayTraThucTe = reader.IsDBNull(reader.GetOrdinal("NgayTraThucTe")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("NgayTraThucTe")),
                            TrangThaiMuon = reader.GetString(reader.GetOrdinal("TrangThaiMuon")),
                            TenSach = reader.GetString(reader.GetOrdinal("TenSach"))
                        };
                        list.Add(muon);
                    }
                }
            }
            return list;
        }

        public bool DanhDauDaTra(int maMuonTra, out int maSach)
        {
            maSach = 0;
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "UPDATE MuonTra SET TrangThaiMuon = N'Đã trả', NgayTraThucTe = GETDATE() OUTPUT DELETED.MaSach WHERE MaMuonTra = @MaMuonTra";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaMuonTra", maMuonTra);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    maSach = Convert.ToInt32(result);
                    return true;
                }
                return false;
            }
        }

        public bool ThemMoiLuotMuon(MuonTraDTO muon)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO MuonTra (MaSach, NguoiMuon, NgayMuon, NgayHenTra, TrangThaiMuon) 
                                 VALUES (@MaSach, @NguoiMuon, GETDATE(), @NgayHenTra, N'Đang mượn')";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSach", muon.MaSach);
                cmd.Parameters.AddWithValue("@NguoiMuon", muon.NguoiMuon);
                cmd.Parameters.AddWithValue("@NgayHenTra", muon.NgayHenTra);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
