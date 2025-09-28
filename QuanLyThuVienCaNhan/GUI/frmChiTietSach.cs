using QuanLyThuVienCaNhan.BLL;
using QuanLyThuVienCaNhan.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVienCaNhan.GUI
{
    public partial class frmChiTietSach : Form
    {
        private int currentMaSach;
        private SachBLL sachBLL;

        // Constructor của form, yêu cầu phải có mã sách để hoạt động
        public frmChiTietSach(int maSach)
        {
            InitializeComponent();
            this.currentMaSach = maSach;
            this.sachBLL = new SachBLL();
        }

        // Khi form được tải lên, lấy dữ liệu và hiển thị
        private void frmChiTietSach_Load(object sender, EventArgs e)
        {
            LoadThongTinSach();
        }

        // Phương thức chính để tải và làm mới thông tin
        private void LoadThongTinSach()
        {
            SachDTO sach = sachBLL.GetSachById(currentMaSach);
            if (sach == null)
            {
                MessageBox.Show("Không tìm thấy thông tin sách hoặc sách đã bị xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Hiển thị thông tin lên các controls
            lblTenSach.Text = sach.TenSach;
            lblTacGia.Text = "bởi " + sach.TenTacGia;
            lblChuDeNam.Text = $"{sach.TenChuDe} • {sach.NamXuatBan}";

            // Hiển thị ảnh bìa
            if (sach.AnhBia != null && sach.AnhBia.Length > 0)
            {
                using (var ms = new MemoryStream(sach.AnhBia))
                {
                    picAnhBia.Image = Image.FromStream(ms);
                }
            }
            else
            {
                // Nếu không có ảnh, dùng ảnh mặc định từ Resources
                picAnhBia.Image = Properties.Resources.default_book_cover;
            }

            // Hiển thị thông tin mượn sách
            if (sach.TrangThai == "Đã mượn")
            {
                lblTrangThaiMuon.Text = "Sách này hiện đang được mượn.";
                // Nâng cao: Cần viết thêm logic để lấy Tên người mượn và Ngày hẹn trả từ bảng MuonTra
            }
            else
            {
                lblTrangThaiMuon.Text = "Sách hiện có sẵn tại thư viện.";
                lblTrangThaiMuon.ForeColor = Color.DarkGreen;
                panel1.BackColor = Color.FromArgb(230, 245, 235);
            }
        }

        // Nút Đóng
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa cuốn sách này không?\nMọi dữ liệu liên quan cũng sẽ bị xóa vĩnh viễn.",
                                             "Xác nhận xóa",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.Yes)
            {
                string result = sachBLL.XoaSach(currentMaSach);
                MessageBox.Show(result);

                if (result.Contains("thành công"))
                {
                    // Gửi tín hiệu về cho form chính rằng dữ liệu đã thay đổi
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        // Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            // Mở form Sửa (frmThemSuaSach), truyền mã sách qua constructor của nó
            frmThemSuaSach formSua = new frmThemSuaSach(this.currentMaSach);
            if (formSua.ShowDialog() == DialogResult.OK)
            {
                // Nếu việc sửa thành công, tải lại thông tin trên form chi tiết này
                LoadThongTinSach();

                // Đồng thời cũng gửi tín hiệu về cho form chính để tải lại danh sách
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}
