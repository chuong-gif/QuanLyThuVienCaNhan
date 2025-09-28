using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DAL;
using QuanLyThuVienCaNhan.DTO;

namespace QuanLyThuVienCaNhan.BLL
{
    public class TacGiaBLL
    {
        private TacGiaDAL dal = new TacGiaDAL();

        public List<TacGiaDTO> GetAllTacGia()
        {
            return dal.GetAllTacGia();
        }

        public string ThemTacGia(TacGiaDTO tacGia)
        {
            if (string.IsNullOrWhiteSpace(tacGia.TenTacGia))
            {
                return "Tên tác giả không được để trống.";
            }

            if (dal.GetAllTacGia().Any(tg => tg.TenTacGia.Equals(tacGia.TenTacGia, StringComparison.OrdinalIgnoreCase)))
            {
                return "Tên tác giả này đã tồn tại.";
            }

            if (dal.ThemTacGia(tacGia))
            {
                return "Thêm tác giả thành công.";
            }
            return "Thêm tác giả thất bại.";
        }

        public string SuaTacGia(TacGiaDTO tacGia)
        {
            if (string.IsNullOrWhiteSpace(tacGia.TenTacGia))
            {
                return "Tên tác giả không được để trống.";
            }

            if (dal.GetAllTacGia().Any(tg => tg.TenTacGia.Equals(tacGia.TenTacGia, StringComparison.OrdinalIgnoreCase) && tg.MaTacGia != tacGia.MaTacGia))
            {
                return "Tên tác giả này đã tồn tại.";
            }

            if (dal.SuaTacGia(tacGia))
            {
                return "Cập nhật thành công.";
            }
            return "Cập nhật thất bại.";
        }

        public string XoaTacGia(int maTacGia)
        {
            // Tương tự Chủ đề, cần kiểm tra xem tác giả có sách nào không trước khi xóa
            // Tạm thời xóa trực tiếp
            if (dal.XoaTacGia(maTacGia))
            {
                return "Xóa thành công.";
            }
            return "Xóa thất bại. Có thể do tác giả đang có sách trong thư viện.";
        }
        // ... (bên trong class TacGiaBLL)

        public int FindOrAddAuthor(string tenTacGia)
        {
            // BLL có thể thêm logic kiểm tra ở đây, ví dụ không cho phép tên tác giả quá ngắn
            if (string.IsNullOrWhiteSpace(tenTacGia)) return -1; // -1 là mã lỗi
            return new TacGiaDAL().FindOrAddAuthor(tenTacGia);
        }
    }
}
