using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVienCaNhan.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // Phương thức helper để tải UserControl vào panel chính
        private void LoadUserControl(UserControl uc)
        {
            pnlMainContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(uc);
        }

        // Khi form chính được tải lên
        private void frmMain_Load(object sender, EventArgs e)
        {
            // Mặc định hiển thị danh sách sách
            LoadUserControl(new ucDanhSachSach());
        }

        // Click nút "Tất Cả Sách"
        private void btnTatCaSach_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucDanhSachSach());
        }

        // Click nút "Chủ đề"
        private void btnChuDe_Click(object sender, EventArgs e)
        {
            // Mở form Quản lý chủ đề dưới dạng một cửa sổ riêng (dialog)
            frmQuanLyChuDe f = new frmQuanLyChuDe();
            f.ShowDialog();
        }

        // === PHẦN MỚI THÊM ===

        // Click nút "Tác giả"
       

        // Click nút "Mượn/Trả"
        private void btnMuonTra_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucQuanLyMuonTra());
        }
    }
}
