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
using QuanLyThuVienCaNhan.DTO;

namespace QuanLyThuVienCaNhan.GUI
{
    public partial class frmMuonSach : Form
    {
        public frmMuonSach()
        {
            InitializeComponent();
        }

        private void frmMuonSach_Load(object sender, EventArgs e)
        {
            // Tải danh sách sách có sẵn
            var sachBLL = new SachBLL();
            cboSach.DataSource = sachBLL.GetSachCoSan();
            cboSach.DisplayMember = "TenSach";
            cboSach.ValueMember = "MaSach";
            cboSach.SelectedIndex = -1; // Mặc định không chọn sách nào

            // Đặt ngày hẹn trả mặc định là 14 ngày sau
            dtpNgayHenTra.Value = DateTime.Today.AddDays(14);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var muon = new MuonTraDTO();
            muon.MaSach = cboSach.SelectedValue != null ? Convert.ToInt32(cboSach.SelectedValue) : 0;
            muon.NguoiMuon = txtNguoiMuon.Text.Trim();
            muon.NgayHenTra = dtpNgayHenTra.Value;

            var muonBLL = new MuonTraBLL();
            string result = muonBLL.ThemMoiLuotMuon(muon);
            MessageBox.Show(result);

            if (result.Contains("thành công"))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
