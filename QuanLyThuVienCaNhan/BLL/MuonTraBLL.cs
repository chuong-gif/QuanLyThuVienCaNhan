using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DAL;
using QuanLyThuVienCaNhan.DTO;

namespace QuanLyThuVienCaNhan.BLL
{
    public class MuonTraBLL
    {
        private MuonTraDAL muonTraDAL = new MuonTraDAL();
        private SachDAL sachDAL = new SachDAL();

        public List<MuonTraDTO> GetSachDangMuon()
        {
            return muonTraDAL.GetSachDangMuon();
        }

        public List<MuonTraDTO> GetLichSu()
        {
            return muonTraDAL.GetLichSu();
        }

        public bool DanhDauDaTra(int maMuonTra)
        {
            // Đây là một "giao dịch" nghiệp vụ
            // 1. Đánh dấu đã trả trong bảng MuonTra
            if (muonTraDAL.DanhDauDaTra(maMuonTra, out int maSach))
            {
                // 2. Nếu thành công, cập nhật trạng thái trong bảng Sach
                sachDAL.UpdateTrangThai(maSach, "Có sẵn");
                return true;
            }
            return false;
        }
        public string ThemMoiLuotMuon(MuonTraDTO muon)
        {
            if (muon.MaSach <= 0) return "Vui lòng chọn một cuốn sách.";
            if (string.IsNullOrWhiteSpace(muon.NguoiMuon)) return "Tên người mượn không được để trống.";
            if (muon.NgayHenTra < DateTime.Today) return "Ngày hẹn trả không hợp lệ.";

            // Giao dịch nghiệp vụ: Thêm lượt mượn và cập nhật trạng thái sách
            if (muonTraDAL.ThemMoiLuotMuon(muon))
            {
                sachDAL.UpdateTrangThai(muon.MaSach, "Đã mượn");
                return "Thêm lượt mượn thành công.";
            }
            return "Thêm lượt mượn thất bại.";
        }
    }
}
