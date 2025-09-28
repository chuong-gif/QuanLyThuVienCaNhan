namespace QuanLyThuVienCaNhan.GUI
{
    partial class frmMain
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

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnMuonTra = new System.Windows.Forms.Button();
            this.btnChuDe = new System.Windows.Forms.Button();
            this.btnTatCaSach = new System.Windows.Forms.Button();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(35)))), ((int)(((byte)(52)))));
            this.pnlSidebar.Controls.Add(this.btnMuonTra);
            this.pnlSidebar.Controls.Add(this.btnChuDe);
            this.pnlSidebar.Controls.Add(this.btnTatCaSach);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(293, 838);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnMuonTra
            // 
            this.btnMuonTra.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMuonTra.FlatAppearance.BorderSize = 0;
            this.btnMuonTra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMuonTra.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMuonTra.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnMuonTra.Location = new System.Drawing.Point(0, 210);
            this.btnMuonTra.Margin = new System.Windows.Forms.Padding(4);
            this.btnMuonTra.Name = "btnMuonTra";
            this.btnMuonTra.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnMuonTra.Size = new System.Drawing.Size(293, 74);
            this.btnMuonTra.TabIndex = 4;
            this.btnMuonTra.Text = "Mượn/Trả";
            this.btnMuonTra.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMuonTra.UseVisualStyleBackColor = true;
            this.btnMuonTra.Click += new System.EventHandler(this.btnMuonTra_Click);
            // 
            // btnChuDe
            // 
            this.btnChuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnChuDe.FlatAppearance.BorderSize = 0;
            this.btnChuDe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChuDe.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnChuDe.Location = new System.Drawing.Point(0, 136);
            this.btnChuDe.Margin = new System.Windows.Forms.Padding(4);
            this.btnChuDe.Name = "btnChuDe";
            this.btnChuDe.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnChuDe.Size = new System.Drawing.Size(293, 74);
            this.btnChuDe.TabIndex = 2;
            this.btnChuDe.Text = "Chủ đề";
            this.btnChuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChuDe.UseVisualStyleBackColor = true;
            this.btnChuDe.Click += new System.EventHandler(this.btnChuDe_Click);
            // 
            // btnTatCaSach
            // 
            this.btnTatCaSach.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTatCaSach.FlatAppearance.BorderSize = 0;
            this.btnTatCaSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTatCaSach.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTatCaSach.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnTatCaSach.Location = new System.Drawing.Point(0, 62);
            this.btnTatCaSach.Margin = new System.Windows.Forms.Padding(4);
            this.btnTatCaSach.Name = "btnTatCaSach";
            this.btnTatCaSach.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnTatCaSach.Size = new System.Drawing.Size(293, 74);
            this.btnTatCaSach.TabIndex = 1;
            this.btnTatCaSach.Text = "Tất Cả Sách";
            this.btnTatCaSach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTatCaSach.UseVisualStyleBackColor = true;
            this.btnTatCaSach.Click += new System.EventHandler(this.btnTatCaSach_Click);
            // 
            // pnlLogo
            // 
            this.pnlLogo.Controls.Add(this.label1);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(293, 62);
            this.pnlLogo.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(293, 62);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thư Viện Của Tôi";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(293, 0);
            this.pnlMainContent.Margin = new System.Windows.Forms.Padding(4);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(1286, 838);
            this.pnlMainContent.TabIndex = 1;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1579, 838);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlSidebar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1594, 875);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thư Viện Của Tôi";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTatCaSach;
        private System.Windows.Forms.Button btnChuDe;
        private System.Windows.Forms.Button btnMuonTra;
    }
}