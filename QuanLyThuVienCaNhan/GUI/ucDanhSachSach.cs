using QuanLyThuVienCaNhan.BLL;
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
    public partial class ucDanhSachSach : UserControl
    {
        private SachBLL sachBLL = new SachBLL();
        private ChuDeBLL chuDeBLL = new ChuDeBLL();

        public ucDanhSachSach()
        {
            InitializeComponent();
        }

        private void ucDanhSachSach_Load(object sender, EventArgs e)
        {
            LoadFilterControls();
            HienThiDanhSachSach();

            txtTimKiem.TextChanged += FilterControls_Changed;
            cboChuDe.SelectedIndexChanged += FilterControls_Changed;
            cboTrangThai.SelectedIndexChanged += FilterControls_Changed;
            cboSapXep.SelectedIndexChanged += FilterControls_Changed;
        }

        private void LoadFilterControls()
        {
            var chuDeList = chuDeBLL.GetAllChuDe();
            chuDeList.Insert(0, new ChuDeDTO { MaChuDe = 0, TenChuDe = "Tất cả chủ đề" });
            cboChuDe.DataSource = chuDeList;
            cboChuDe.DisplayMember = "TenChuDe";
            cboChuDe.ValueMember = "MaChuDe";

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tất cả");
            cboTrangThai.Items.Add("Có sẵn");
            cboTrangThai.Items.Add("Đã mượn");
            cboTrangThai.SelectedIndex = 0;

            cboSapXep.Items.Clear();
            cboSapXep.Items.Add("Mới nhất");
            cboSapXep.Items.Add("Tên sách (A-Z)");
            cboSapXep.Items.Add("Tên sách (Z-A)");
            cboSapXep.SelectedIndex = 0;
        }

        private void HienThiDanhSachSach()
        {
            string keyword = txtTimKiem.Text;
            int maChuDe = cboChuDe.SelectedValue != null ? Convert.ToInt32(cboChuDe.SelectedValue) : 0;
            string trangThai = cboTrangThai.SelectedItem != null ? cboTrangThai.SelectedItem.ToString() : "Tất cả";
            string sapXep = cboSapXep.SelectedItem != null ? cboSapXep.SelectedItem.ToString() : "Mới nhất";

            var tatCaSach = sachBLL.GetAllSach(keyword, maChuDe, trangThai);

            if (sapXep == "Tên sách (A-Z)")
                tatCaSach = tatCaSach.OrderBy(s => s.TenSach).ToList();
            else if (sapXep == "Tên sách (Z-A)")
                tatCaSach = tatCaSach.OrderByDescending(s => s.TenSach).ToList();
            else if (sapXep == "Mới nhất")
                tatCaSach = tatCaSach.OrderByDescending(s => s.MaSach).ToList();

            flpContainer.Controls.Clear();
            foreach (var sach in tatCaSach)
            {
                var card = new ucSachCard();
                card.LoadSach(sach);
                card.DataChanged += Card_DataChanged;
                flpContainer.Controls.Add(card);
            }
        }

        private void FilterControls_Changed(object sender, EventArgs e)
        {
            HienThiDanhSachSach();
        }

        private void Card_DataChanged(object sender, EventArgs e)
        {
            HienThiDanhSachSach();
        }

        private void btnThemSach_Click(object sender, EventArgs e)
        {
            frmThemSuaSach formThem = new frmThemSuaSach();
            if (formThem.ShowDialog() == DialogResult.OK)
            {
                HienThiDanhSachSach();
            }
        }
    }
}

