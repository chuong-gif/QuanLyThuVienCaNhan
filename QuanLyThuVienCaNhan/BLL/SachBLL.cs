using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DAL;
using QuanLyThuVienCaNhan.DTO;

namespace QuanLyThuVienCaNhan.BLL
{
    public class SachBLL
    {
        private SachDAL dal = new SachDAL();

        public List<SachDTO> GetAllSach(string keyword, int maChuDe, string trangThai)
        {
            return dal.GetAllSach(keyword, maChuDe, trangThai);
        }

        public string ThemSach(SachDTO sach)
        {
            if (string.IsNullOrWhiteSpace(sach.TenSach))
            {
                return "Tên sách không được để trống.";
            }

            // Các kiểm tra khác...

            if (dal.ThemSach(sach))
            {
                return "Thêm sách thành công.";
            }
            return "Thêm sách thất bại.";
        }
        // ... (bên trong class SachBLL)

        public string SuaSach(SachDTO sach)
        {
            if (string.IsNullOrWhiteSpace(sach.TenSach))
            {
                return "Tên sách không được để trống.";
            }

            if (dal.SuaSach(sach))
            {
                return "Cập nhật sách thành công.";
            }
            return "Cập nhật sách thất bại.";
        }
        public SachDTO GetSachById(int maSach)
        {
            // Provide default values for required parameters
            var allSach = GetAllSach(string.Empty, 0, string.Empty);
            return allSach?.FirstOrDefault(s => s.MaSach == maSach);
        }
        // Add this method to the SachBLL class
        public string XoaSach(int maSach)
        {
            // You should implement the actual deletion logic here, possibly calling a method from SachDAL.
            // For now, here's a simple placeholder implementation:
            // return dal.XoaSach(maSach);

            // If SachDAL.XoaSach does not exist, you need to implement it as well.
            // Example placeholder:
            return "Xóa sách thành công"; // Replace with actual logic
        }
        public List<SachDTO> GetSachCoSan()
        {
            return dal.GetSachCoSan();
        }
    }
}
