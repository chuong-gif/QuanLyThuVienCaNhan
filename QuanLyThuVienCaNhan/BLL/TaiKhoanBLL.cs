using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThuVienCaNhan.DAL;
using QuanLyThuVienCaNhan.DTO;

namespace QuanLyThuVienCaNhan.BLL
{
    public class TaiKhoanBLL
    {
        private TaiKhoanDAL dal = new TaiKhoanDAL();

        public TaiKhoanDTO Login(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                return null;
            }
            // Logic hash mật khẩu nên được thêm ở đây
            return dal.GetTaiKhoan(tenDangNhap, matKhau);
        }
    }
}
