using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThuVienCaNhan.DTO
{
    public class SachDTO
    {
        // Các thuộc tính cơ bản tương ứng với CSDL
        public int MaSach { get; set; }
        public string TenSach { get; set; }
        public int MaTacGia { get; set; }
        public int MaChuDe { get; set; }
        public int? NamXuatBan { get; set; }
        public string TrangThai { get; set; }
        public byte[] AnhBia { get; set; }

        // Các thuộc tính mở rộng để tiện cho việc hiển thị, lấy từ lệnh JOIN
        public string TenTacGia { get; set; }
        public string TenChuDe { get; set; }
    }
}
