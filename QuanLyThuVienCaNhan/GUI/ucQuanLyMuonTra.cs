using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyThuVienCaNhan.BLL;

namespace QuanLyThuVienCaNhan.GUI
{
    public partial class ucQuanLyMuonTra : UserControl
    {
        private MuonTraBLL bll = new MuonTraBLL();

        public ucQuanLyMuonTra()
        {
            InitializeComponent();
        }

        private void ucQuanLyMuonTra_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            // Tải dữ liệu cho cả 2 bảng
            dgvDangMuon.DataSource = bll.GetSachDangMuon();
            dgvLichSu.DataSource = bll.GetLichSu();

            // Cấu hình giao diện cho cả 2 bảng
            SetupDgvDangMuon();
            SetupDgvLichSu(); // <-- Gọi hàm mới
        }

        private void SetupDgvDangMuon()
        {
            dgvDangMuon.Columns["MaMuonTra"].Visible = false;
            dgvDangMuon.Columns["MaSach"].Visible = false;
            dgvDangMuon.Columns["NgayMuon"].Visible = false;
            dgvDangMuon.Columns["NgayTraThucTe"].Visible = false;
            dgvDangMuon.Columns["TrangThaiMuon"].Visible = false;

            dgvDangMuon.Columns["TenSach"].HeaderText = "Tên Sách";
            dgvDangMuon.Columns["NguoiMuon"].HeaderText = "Người Mượn";
            dgvDangMuon.Columns["NgayHenTra"].HeaderText = "Ngày Hẹn Trả";

            if (dgvDangMuon.Columns["colTraSach"] == null)
            {
                var btnCol = new DataGridViewButtonColumn();
                btnCol.Name = "colTraSach";
                btnCol.HeaderText = "Hành động";
                btnCol.Text = "Đánh dấu đã trả";
                btnCol.UseColumnTextForButtonValue = true;
                btnCol.DefaultCellStyle.Padding = new Padding(5);
                dgvDangMuon.Columns.Add(btnCol);
            }
        }

        // === PHƯƠNG THỨC MỚI ĐƯỢC THÊM VÀO ===
        private void SetupDgvLichSu()
        {
            // Tự động điều chỉnh kích thước cột
            dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Ẩn các cột ID không cần thiết
            dgvLichSu.Columns["MaMuonTra"].Visible = false;
            dgvLichSu.Columns["MaSach"].Visible = false;

            // Đặt lại tên cho các cột tiêu đề
            dgvLichSu.Columns["TenSach"].HeaderText = "Tên Sách";
            dgvLichSu.Columns["NguoiMuon"].HeaderText = "Người Mượn";
            dgvLichSu.Columns["NgayMuon"].HeaderText = "Ngày Mượn";
            dgvLichSu.Columns["NgayHenTra"].HeaderText = "Ngày Hẹn Trả";
            dgvLichSu.Columns["NgayTraThucTe"].HeaderText = "Ngày Trả Thực Tế";
            dgvLichSu.Columns["TrangThaiMuon"].HeaderText = "Tình Trạng";

            // Định dạng lại cột ngày tháng cho dễ đọc
            dgvLichSu.Columns["NgayMuon"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvLichSu.Columns["NgayHenTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvLichSu.Columns["NgayTraThucTe"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }
        // ===================================

        private void dgvDangMuon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDangMuon.Columns[e.ColumnIndex].Name == "colTraSach")
            {
                int maMuonTra = Convert.ToInt32(dgvDangMuon.Rows[e.RowIndex].Cells["MaMuonTra"].Value);
                string tenSach = dgvDangMuon.Rows[e.RowIndex].Cells["TenSach"].Value.ToString();

                var confirm = MessageBox.Show($"Xác nhận sách '{tenSach}' đã được trả?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    if (bll.DanhDauDaTra(maMuonTra))
                    {
                        MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnMuonSachMoi_Click(object sender, EventArgs e)
        {
            frmMuonSach frm = new frmMuonSach();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
    }

}
