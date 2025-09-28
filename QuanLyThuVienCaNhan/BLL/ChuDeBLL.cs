using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DAL;
using QuanLyThuVienCaNhan.DTO;

namespace QuanLyThuVienCaNhan.BLL
{
    public class ChuDeBLL
    {
        private ChuDeDAL dal = new ChuDeDAL();

        public List<ChuDeDTO> GetAllChuDe()
        {
            return dal.GetAllChuDe();
        }

        public string ThemChuDe(ChuDeDTO chuDe)
        {
            // ===== QUY TẮC NGHIỆP VỤ =====
            // 1. Tên chủ đề không được để trống
            if (string.IsNullOrWhiteSpace(chuDe.TenChuDe))
            {
                return "Tên chủ đề không được để trống.";
            }

            // 2. Tên chủ đề không được trùng
            List<ChuDeDTO> listHienCo = dal.GetAllChuDe();
            if (listHienCo.Any(c => c.TenChuDe.Equals(chuDe.TenChuDe, StringComparison.OrdinalIgnoreCase)))
            {
                return "Tên chủ đề này đã tồn tại.";
            }

            // Nếu hợp lệ thì gọi DAL để thêm
            if (dal.ThemChuDe(chuDe))
            {
                return "Thêm chủ đề thành công.";
            }
            else
            {
                return "Thêm chủ đề thất bại.";
            }
        }

        public string SuaChuDe(ChuDeDTO chuDe)
        {
            // ===== QUY TẮC NGHIỆP VỤ =====
            if (string.IsNullOrWhiteSpace(chuDe.TenChuDe))
            {
                return "Tên chủ đề không được để trống.";
            }

            List<ChuDeDTO> listHienCo = dal.GetAllChuDe();
            if (listHienCo.Any(c => c.TenChuDe.Equals(chuDe.TenChuDe, StringComparison.OrdinalIgnoreCase) && c.MaChuDe != chuDe.MaChuDe))
            {
                return "Tên chủ đề này đã tồn tại.";
            }

            if (dal.SuaChuDe(chuDe))
            {
                return "Cập nhật thành công.";
            }
            else
            {
                return "Cập nhật thất bại.";
            }
        }

        public string XoaChuDe(int maChuDe)
        {
            // ===== QUY TẮC NGHIỆP VỤ (Nâng cao) =====
            // Kiểm tra xem chủ đề này có đang được sách nào sử dụng không
            // (Phần này sẽ cần tạo SachDAL và SachBLL để kiểm tra)
            // Tạm thời, chúng ta sẽ xóa trực tiếp.

            if (dal.XoaChuDe(maChuDe))
            {
                return "Xóa thành công.";
            }
            else
            {
                return "Xóa thất bại. Có thể do chủ đề đang được sử dụng.";
            }
        }
    }
}
