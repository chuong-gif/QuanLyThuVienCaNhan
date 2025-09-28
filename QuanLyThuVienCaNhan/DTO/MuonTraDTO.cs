using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThuVienCaNhan.DTO
{
    public class MuonTraDTO
    {
        public int MaMuonTra { get; set; }
        public int MaSach { get; set; }
        public string NguoiMuon { get; set; }
        public DateTime NgayMuon { get; set; }
        public DateTime NgayHenTra { get; set; }
        public DateTime? NgayTraThucTe { get; set; } // Dấu ? cho biết có thể null
        public string TrangThaiMuon { get; set; }

        // Thuộc tính mở rộng để hiển thị trên giao diện
        public string TenSach { get; set; }
    }
}
