namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class HoaDonMua_CTForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboNhanVien = new ComboBox();
            cboNhaCungCap = new ComboBox();
            dtpNgayLap = new DateTimePicker();
            txtGhiChu = new TextBox();
            txtMaHoaDon = new TextBox();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label1 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            groupBox2 = new GroupBox();
            pcbXacNhanMua = new PictureBox();
            pcbXoa = new PictureBox();
            dgvHoaDonMua_CT = new DataGridView();
            SanPhamID = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            numSoLuongMua = new NumericUpDown();
            numDonGiaMua = new NumericUpDown();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cboSanPham = new ComboBox();
            groupBox1 = new GroupBox();
            pcbXuat = new PictureBox();
            pcbNhap = new PictureBox();
            pcbThoat = new PictureBox();
            pcbInHoaDon = new PictureBox();
            pcbLuu = new PictureBox();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXacNhanMua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonMua_CT).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongMua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaMua).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).BeginInit();
            SuspendLayout();
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(476, 69);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(226, 27);
            cboNhanVien.TabIndex = 12;
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(476, 28);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(226, 27);
            cboNhaCungCap.TabIndex = 13;
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.Format = DateTimePickerFormat.Short;
            dtpNgayLap.Location = new Point(129, 69);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(193, 27);
            dtpNgayLap.TabIndex = 11;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(817, 26);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(211, 27);
            txtGhiChu.TabIndex = 9;
            // 
            // txtMaHoaDon
            // 
            txtMaHoaDon.Location = new Point(129, 31);
            txtMaHoaDon.Name = "txtMaHoaDon";
            txtMaHoaDon.Size = new Size(193, 27);
            txtMaHoaDon.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(347, 75);
            label4.Name = "label4";
            label4.Size = new Size(105, 19);
            label4.TabIndex = 4;
            label4.Text = "Nhân viên lập:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(17, 75);
            label2.Name = "label2";
            label2.Size = new Size(73, 19);
            label2.TabIndex = 5;
            label2.Text = "Ngày lập:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(347, 34);
            label3.Name = "label3";
            label3.Size = new Size(104, 19);
            label3.TabIndex = 6;
            label3.Text = "Nhà cung cấp:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Location = new Point(724, 31);
            label5.Name = "label5";
            label5.Size = new Size(67, 19);
            label5.TabIndex = 7;
            label5.Text = "Ghi chú:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(17, 36);
            label1.Name = "label1";
            label1.Size = new Size(94, 19);
            label1.TabIndex = 8;
            label1.Text = "Mã hóa đơn:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.DimGray;
            groupBox2.Controls.Add(pcbXacNhanMua);
            groupBox2.Controls.Add(pcbXoa);
            groupBox2.Controls.Add(dgvHoaDonMua_CT);
            groupBox2.Controls.Add(numSoLuongMua);
            groupBox2.Controls.Add(numDonGiaMua);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.Location = new Point(173, 166);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1040, 505);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết hóa đơn mua";
            // 
            // pcbXacNhanMua
            // 
            pcbXacNhanMua.Image = Properties.Resources.xacnhan;
            pcbXacNhanMua.Location = new Point(669, 13);
            pcbXacNhanMua.Name = "pcbXacNhanMua";
            pcbXacNhanMua.Size = new Size(122, 74);
            pcbXacNhanMua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXacNhanMua.TabIndex = 13;
            pcbXacNhanMua.TabStop = false;
            pcbXacNhanMua.Click += pcbXacNhanMua_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.DimGray;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(850, 14);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(89, 73);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 12;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // dgvHoaDonMua_CT
            // 
            dgvHoaDonMua_CT.AllowUserToAddRows = false;
            dgvHoaDonMua_CT.AllowUserToDeleteRows = false;
            dgvHoaDonMua_CT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonMua_CT.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonMua_CT.Columns.AddRange(new DataGridViewColumn[] { SanPhamID, TenSanPham, DonGia, SoLuong, TongTien });
            dgvHoaDonMua_CT.Location = new Point(6, 93);
            dgvHoaDonMua_CT.MultiSelect = false;
            dgvHoaDonMua_CT.Name = "dgvHoaDonMua_CT";
            dgvHoaDonMua_CT.RowHeadersWidth = 51;
            dgvHoaDonMua_CT.Size = new Size(1028, 406);
            dgvHoaDonMua_CT.TabIndex = 6;
            // 
            // SanPhamID
            // 
            SanPhamID.DataPropertyName = "SanPhamID";
            SanPhamID.HeaderText = "ID";
            SanPhamID.MinimumWidth = 6;
            SanPhamID.Name = "SanPhamID";
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "Đơn giá mua";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số lượng mua";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            // 
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            TongTien.HeaderText = "Tổng tiền";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            // 
            // numSoLuongMua
            // 
            numSoLuongMua.Location = new Point(453, 60);
            numSoLuongMua.Name = "numSoLuongMua";
            numSoLuongMua.Size = new Size(150, 27);
            numSoLuongMua.TabIndex = 4;
            // 
            // numDonGiaMua
            // 
            numDonGiaMua.Location = new Point(242, 60);
            numDonGiaMua.Name = "numDonGiaMua";
            numDonGiaMua.Size = new Size(150, 27);
            numDonGiaMua.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Location = new Point(453, 37);
            label6.Name = "label6";
            label6.Size = new Size(107, 19);
            label6.TabIndex = 3;
            label6.Text = "Số lượng mua:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Location = new Point(242, 37);
            label7.Name = "label7";
            label7.Size = new Size(99, 19);
            label7.TabIndex = 3;
            label7.Text = "Đơn giá mua:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.White;
            label8.Location = new Point(20, 37);
            label8.Name = "label8";
            label8.Size = new Size(78, 19);
            label8.TabIndex = 3;
            label8.Text = "Sản phẩm:";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(20, 60);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(164, 27);
            cboSanPham.TabIndex = 1;
            cboSanPham.SelectionChangeCommitted += cboSanPham_SelectionChangeCommitted;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DimGray;
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtMaHoaDon);
            groupBox1.Controls.Add(dtpNgayLap);
            groupBox1.Controls.Add(cboNhaCungCap);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(label5);
            groupBox1.Location = new Point(173, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1034, 125);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hóa đơn mua";
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.MediumTurquoise;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(12, 583);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(111, 80);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 22;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.MediumTurquoise;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(12, 445);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(111, 80);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 21;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.MediumTurquoise;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(12, 303);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(111, 80);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 23;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbInHoaDon
            // 
            pcbInHoaDon.Image = Properties.Resources.invoiec;
            pcbInHoaDon.Location = new Point(12, 166);
            pcbInHoaDon.Name = "pcbInHoaDon";
            pcbInHoaDon.Size = new Size(111, 86);
            pcbInHoaDon.SizeMode = PictureBoxSizeMode.Zoom;
            pcbInHoaDon.TabIndex = 24;
            pcbInHoaDon.TabStop = false;
            pcbInHoaDon.Click += pcbInHoaDon_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.MediumTurquoise;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(12, 40);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(111, 80);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 25;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // HoaDonMua_CTForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1326, 706);
            Controls.Add(pcbLuu);
            Controls.Add(pcbInHoaDon);
            Controls.Add(pcbThoat);
            Controls.Add(pcbXuat);
            Controls.Add(pcbNhap);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "HoaDonMua_CTForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hoá Đơn Mua Chi Tiết";
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXacNhanMua).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonMua_CT).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongMua).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaMua).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboNhanVien;
        private ComboBox cboNhaCungCap;
        private DateTimePicker dtpNgayLap;
        private TextBox txtGhiChu;
        private TextBox txtMaHoaDon;
        private Label label4;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox groupBox2;
        private DataGridView dgvHoaDonMua_CT;
        private NumericUpDown numSoLuongMua;
        private NumericUpDown numDonGiaMua;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox cboSanPham;
        private GroupBox groupBox1;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbThoat;
        private PictureBox pcbInHoaDon;
        private PictureBox pcbLuu;
        private PictureBox pcbXacNhanMua;
        private PictureBox pcbXoa;
        private DataGridViewTextBoxColumn SanPhamID;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn TongTien;
    }
}