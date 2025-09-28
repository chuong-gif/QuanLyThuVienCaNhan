using QuanLyThuVienCaNhan.BLL;
using QuanLyThuVienCaNhan.DAL;
using QuanLyThuVienCaNhan.DTO;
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
    public partial class frmQuanLyChuDe : Form
    {
        private ChuDeBLL bll = new ChuDeBLL();
        private ChuDeDTO selectedChuDe = null; // Lưu chủ đề đang được chọn

        public frmQuanLyChuDe()
        {
            InitializeComponent();
        }

        private void frmQuanLyChuDe_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            // Gọi BLL để lấy danh sách
            dgvChuDe.DataSource = bll.GetAllChuDe();
            // Cấu hình DataGridView
            dgvChuDe.Columns["MaChuDe"].HeaderText = "ID";
            dgvChuDe.Columns["TenChuDe"].HeaderText = "Tên Chủ Đề";
            dgvChuDe.Columns["TenChuDe"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ChuDeDTO newChuDe = new ChuDeDTO
            {
                TenChuDe = txtTenChuDe.Text
            };

            // Gọi BLL để xử lý
            string result = bll.ThemChuDe(newChuDe);
            MessageBox.Show(result);

            // Tải lại dữ liệu nếu thành công
            if (result.Contains("thành công"))
            {
                LoadData();
                txtTenChuDe.Clear();
            }
        }

        private void dgvChuDe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Lấy thông tin dòng được chọn và hiển thị lên textbox
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvChuDe.Rows[e.RowIndex];
                selectedChuDe = new ChuDeDTO
                {
                    MaChuDe = Convert.ToInt32(row.Cells["MaChuDe"].Value),
                    TenChuDe = row.Cells["TenChuDe"].Value.ToString()
                };
                txtTenChuDe.Text = selectedChuDe.TenChuDe;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedChuDe == null)
            {
                MessageBox.Show("Vui lòng chọn một chủ đề để sửa.");
                return;
            }

            // Cập nhật tên mới từ textbox
            selectedChuDe.TenChuDe = txtTenChuDe.Text;

            string result = bll.SuaChuDe(selectedChuDe);
            MessageBox.Show(result);

            if (result.Contains("thành công"))
            {
                LoadData();
                txtTenChuDe.Clear();
                selectedChuDe = null;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedChuDe == null)
            {
                MessageBox.Show("Vui lòng chọn một chủ đề để xóa.");
                return;
            }

            // Xác nhận trước khi xóa
            DialogResult dialogResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa chủ đề '{selectedChuDe.TenChuDe}' không?",
                                                       "Xác nhận xóa", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                string result = bll.XoaChuDe(selectedChuDe.MaChuDe);
                MessageBox.Show(result);

                if (result.Contains("thành công"))
                {
                    LoadData();
                    txtTenChuDe.Clear();
                    selectedChuDe = null;
                }
            }
        }
    }
}
