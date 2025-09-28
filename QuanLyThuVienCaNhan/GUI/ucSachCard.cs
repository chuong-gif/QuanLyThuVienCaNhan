using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyThuVienCaNhan.DTO;
using System.IO;

namespace QuanLyThuVienCaNhan.GUI
{
    public partial class ucSachCard : UserControl
    {
        private int MaSach;
        public ucSachCard()
        {
            InitializeComponent();
        }

        public void LoadSach(SachDTO sach)
        {
            this.MaSach = sach.MaSach;
            lblTenSach.Text = sach.TenSach;
            lblTacGia.Text = sach.TenTacGia;
            lblChuDeNam.Text = $"{sach.TenChuDe} • {sach.NamXuatBan}";
            lblTrangThai.Text = sach.TrangThai;

            // Đổi màu trạng thái
            if (sach.TrangThai == "Có sẵn")
            {
                lblTrangThai.BackColor = Color.FromArgb(40, 167, 69); // Green
            }
            else // Đã mượn
            {
                lblTrangThai.BackColor = Color.FromArgb(255, 193, 7); // Yellow/Orange
            }

            // Hiển thị ảnh bìa
            if (sach.AnhBia != null && sach.AnhBia.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(sach.AnhBia))
                {
                    picAnhBia.Image = Image.FromStream(ms);
                }
            }
            else
            {
                // Nếu không có ảnh, dùng ảnh mặc định
                // Bạn cần thêm 1 file ảnh vào Resources của project
                // picAnhBia.Image = Properties.Resources.default_book_cover; 
            }
        }
        // Thêm sự kiện Click cho pnlCard
        private void pnlCard_Click(object sender, EventArgs e)
        {
            frmChiTietSach frm = new frmChiTietSach(this.MaSach);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Nếu có sự kiện sửa/xóa, cần có cơ chế để báo cho form chính tải lại
                // Cách đơn giản nhất là tạo một sự kiện public
                DataChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        public event EventHandler DataChanged;

        private void picAnhBia_Click(object sender, EventArgs e)
        {

        }

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ucSachCard_Load(object sender, EventArgs e)
        {

        }
    }
}
