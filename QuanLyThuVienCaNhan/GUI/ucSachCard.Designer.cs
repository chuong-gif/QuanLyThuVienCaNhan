namespace QuanLyThuVienCaNhan.GUI
{
    partial class ucSachCard
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { /* ... code có sẵn ... */ }
        #region Component Designer generated code
        private void InitializeComponent()
        {
            this.lblTenSach = new System.Windows.Forms.Label();
            this.lblTacGia = new System.Windows.Forms.Label();
            this.lblChuDeNam = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.picAnhBia = new System.Windows.Forms.PictureBox();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhBia)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTenSach
            // 
            this.lblTenSach.AutoSize = true;
            this.lblTenSach.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenSach.Location = new System.Drawing.Point(11, 271);
            this.lblTenSach.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenSach.MaximumSize = new System.Drawing.Size(240, 0);
            this.lblTenSach.Name = "lblTenSach";
            this.lblTenSach.Size = new System.Drawing.Size(215, 25);
            this.lblTenSach.TabIndex = 1;
            this.lblTenSach.Text = "A Brief History of Time";
            this.lblTenSach.Click += new System.EventHandler(this.pnlCard_Click);
            // 
            // lblTacGia
            // 
            this.lblTacGia.AutoSize = true;
            this.lblTacGia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTacGia.ForeColor = System.Drawing.Color.Gray;
            this.lblTacGia.Location = new System.Drawing.Point(12, 302);
            this.lblTacGia.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTacGia.Name = "lblTacGia";
            this.lblTacGia.Size = new System.Drawing.Size(125, 20);
            this.lblTacGia.TabIndex = 2;
            this.lblTacGia.Text = "Stephen Hawking";
            this.lblTacGia.Click += new System.EventHandler(this.pnlCard_Click);
            // 
            // lblChuDeNam
            // 
            this.lblChuDeNam.AutoSize = true;
            this.lblChuDeNam.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChuDeNam.ForeColor = System.Drawing.Color.Gray;
            this.lblChuDeNam.Location = new System.Drawing.Point(12, 332);
            this.lblChuDeNam.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChuDeNam.Name = "lblChuDeNam";
            this.lblChuDeNam.Size = new System.Drawing.Size(102, 20);
            this.lblChuDeNam.TabIndex = 3;
            this.lblChuDeNam.Text = "History • 1988";
            this.lblChuDeNam.Click += new System.EventHandler(this.pnlCard_Click);
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblTrangThai);
            this.pnlCard.Controls.Add(this.picAnhBia);
            this.pnlCard.Controls.Add(this.lblChuDeNam);
            this.pnlCard.Controls.Add(this.lblTenSach);
            this.pnlCard.Controls.Add(this.lblTacGia);
            this.pnlCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(7, 6);
            this.pnlCard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(266, 370);
            this.pnlCard.TabIndex = 4;
            this.pnlCard.Click += new System.EventHandler(this.pnlCard_Click);
            this.pnlCard.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrangThai.ForeColor = System.Drawing.Color.White;
            this.lblTrangThai.Location = new System.Drawing.Point(16, 234);
            this.lblTrangThai.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Padding = new System.Windows.Forms.Padding(7, 2, 7, 2);
            this.lblTrangThai.Size = new System.Drawing.Size(86, 24);
            this.lblTrangThai.TabIndex = 4;
            this.lblTrangThai.Text = "Đã mượn";
            this.lblTrangThai.Click += new System.EventHandler(this.pnlCard_Click);
            // 
            // picAnhBia
            // 
            this.picAnhBia.Dock = System.Windows.Forms.DockStyle.Top;
            this.picAnhBia.Image = global::QuanLyThuVienCaNhan.Properties.Resources.default_book_cover;
            this.picAnhBia.Location = new System.Drawing.Point(0, 0);
            this.picAnhBia.Margin = new System.Windows.Forms.Padding(4);
            this.picAnhBia.Name = "picAnhBia";
            this.picAnhBia.Size = new System.Drawing.Size(264, 222);
            this.picAnhBia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picAnhBia.TabIndex = 0;
            this.picAnhBia.TabStop = false;
            this.picAnhBia.Click += new System.EventHandler(this.pnlCard_Click);
            // 
            // ucSachCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCard);
            this.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.Name = "ucSachCard";
            this.Padding = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.Size = new System.Drawing.Size(280, 382);
            this.Load += new System.EventHandler(this.ucSachCard_Load);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhBia)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.PictureBox picAnhBia;
        private System.Windows.Forms.Label lblTenSach;
        private System.Windows.Forms.Label lblTacGia;
        private System.Windows.Forms.Label lblChuDeNam;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblTrangThai;
    }
}
