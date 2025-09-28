using QuanLyThuVienCaNhan.BLL;
using QuanLyThuVienCaNhan.DTO;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyThuVienCaNhan.GUI
{
    public partial class frmThemSuaSach : Form
    {
        private int? currentMaSach = null;
        private byte[] anhBiaBytes = null;

        public frmThemSuaSach()
        {
            InitializeComponent();
        }

        public frmThemSuaSach(int maSach)
        {
            InitializeComponent();
            this.currentMaSach = maSach;
            this.Text = "Chỉnh sửa thông tin sách";
            btnLuu.Text = "Lưu thay đổi";
        }

        private void frmThemSuaSach_Load(object sender, EventArgs e)
        {
            LoadTacGia();
            LoadChuDe();

            if (currentMaSach != null)
            {
                var sach = new SachBLL().GetSachById(currentMaSach.Value);
                if (sach != null)
                {
                    txtTenSach.Text = sach.TenSach;
                    cboTacGia.SelectedValue = sach.MaTacGia;
                    cboChuDe.SelectedValue = sach.MaChuDe;
                    numNamXuatBan.Value = sach.NamXuatBan ?? DateTime.Now.Year;

                    if (sach.AnhBia != null)
                    {
                        anhBiaBytes = sach.AnhBia;
                        using (var ms = new MemoryStream(anhBiaBytes))
                        {
                            picAnhBia.Image = Image.FromStream(ms);
                        }
                    }
                }
            }
            else
            {
                numNamXuatBan.Value = DateTime.Now.Year;
            }
        }

        private void LoadTacGia()
        {
            var bll = new TacGiaBLL();
            cboTacGia.DataSource = bll.GetAllTacGia();
            cboTacGia.DisplayMember = "TenTacGia";
            cboTacGia.ValueMember = "MaTacGia";
        }

        private void LoadChuDe()
        {
            var bll = new ChuDeBLL();
            cboChuDe.DataSource = bll.GetAllChuDe();
            cboChuDe.DisplayMember = "TenChuDe";
            cboChuDe.ValueMember = "MaChuDe";
        }

        private byte[] ImageToByteArray(Image image)
        {
            if (image == null) return null;
            using (var ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                picAnhBia.Image = Image.FromFile(openFile.FileName);
                anhBiaBytes = ImageToByteArray(picAnhBia.Image);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem ComboBox đã tải xong dữ liệu chưa
            if (cboTacGia.Items.Count > 0 && cboTacGia.SelectedValue == null && string.IsNullOrWhiteSpace(cboTacGia.Text))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập tên tác giả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboChuDe.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn chủ đề.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Lấy tên tác giả từ TEXT người dùng nhập vào
            string tenTacGia = cboTacGia.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenTacGia))
            {
                MessageBox.Show("Tên tác giả không được để trống.");
                return;
            }

            // 3. Tự động tìm hoặc thêm tác giả mới và lấy về ID
            var tacGiaBLL = new TacGiaBLL();
            int maTacGia = tacGiaBLL.FindOrAddAuthor(tenTacGia);

            if (maTacGia == -1) // Kiểm tra lỗi trả về từ BLL
            {
                MessageBox.Show("Tên tác giả không hợp lệ.");
                return;
            }

            // Tạo đối tượng SachDTO
            SachDTO sach = new SachDTO();
            sach.TenSach = txtTenSach.Text.Trim();
            sach.MaTacGia = maTacGia;
            sach.MaChuDe = Convert.ToInt32(cboChuDe.SelectedValue);
            sach.NamXuatBan = (int)numNamXuatBan.Value;
            sach.AnhBia = anhBiaBytes;

            var sachBLL = new SachBLL();
            string result = "";

            if (currentMaSach == null) // Chức năng THÊM
            {
                result = sachBLL.ThemSach(sach);
            }
            else // Chức năng SỬA
            {
                sach.MaSach = currentMaSach.Value;
                // --- THAY ĐỔI CHÍNH Ở ĐÂY ---
                // Kích hoạt hàm sửa sách đã xây dựng, thay thế cho MessageBox
                result = sachBLL.SuaSach(sach);
                // ---------------------------
            }

            MessageBox.Show(result);

            if (result.Contains("thành công"))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
