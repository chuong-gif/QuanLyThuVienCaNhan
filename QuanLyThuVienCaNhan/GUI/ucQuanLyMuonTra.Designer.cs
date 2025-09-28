namespace QuanLyThuVienCaNhan.GUI
{
    partial class ucQuanLyMuonTra
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnMuonSachMoi = new System.Windows.Forms.Button();
            this.dgvLichSu = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvDangMuon = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangMuon)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.btnMuonSachMoi);
            this.panel1.Controls.Add(this.dgvLichSu);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dgvDangMuon);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(36, 75);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(729, 477);
            this.panel1.TabIndex = 8;
            // 
            // btnMuonSachMoi
            // 
            this.btnMuonSachMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMuonSachMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnMuonSachMoi.FlatAppearance.BorderSize = 0;
            this.btnMuonSachMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMuonSachMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnMuonSachMoi.ForeColor = System.Drawing.Color.White;
            this.btnMuonSachMoi.Location = new System.Drawing.Point(579, 11);
            this.btnMuonSachMoi.Name = "btnMuonSachMoi";
            this.btnMuonSachMoi.Size = new System.Drawing.Size(123, 32);
            this.btnMuonSachMoi.TabIndex = 7;
            this.btnMuonSachMoi.Text = "+ Mượn Sách Mới";
            this.btnMuonSachMoi.UseVisualStyleBackColor = false;
            this.btnMuonSachMoi.Click += new System.EventHandler(this.btnMuonSachMoi_Click);
            // 
            // dgvLichSu
            // ... (Phần code cho dgvLichSu và các control khác giữ nguyên như lần trước)
            // 
            this.dgvLichSu.Location = new System.Drawing.Point(26, 276);
            this.dgvLichSu.Size = new System.Drawing.Size(676, 175);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(22, 243);
            // 
            // dgvDangMuon
            // 
            this.dgvDangMuon.Location = new System.Drawing.Point(26, 49);
            this.dgvDangMuon.Size = new System.Drawing.Size(676, 175);
            this.dgvDangMuon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDangMuon_CellContentClick);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(22, 16);
            // 
            // label1
            // ...
            // 
            // ucQuanLyMuonTra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "ucQuanLyMuonTra";
            this.Size = new System.Drawing.Size(800, 580);
            this.Load += new System.EventHandler(this.ucQuanLyMuonTra_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangMuon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvLichSu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvDangMuon;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnMuonSachMoi;
    }
}