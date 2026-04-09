namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class HoaDonBan_CTForm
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
            groupBox1 = new GroupBox();
            txtGhiChuHoaDon = new TextBox();
            cboLoaiHoaDon = new ComboBox();
            cboKhachHang = new ComboBox();
            cboNhanVien = new ComboBox();
            label7 = new Label();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            pcbXoa = new PictureBox();
            pcbXacNhanBan = new PictureBox();
            dgvHoaDonBan_CT = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            SoLuongBan = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            numSoLuongBan = new NumericUpDown();
            numDonGiaBan = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            cboSanPham = new ComboBox();
            pcbLuu = new PictureBox();
            pcbInHoaDon = new PictureBox();
            pcbThoat = new PictureBox();
            pcbXuat = new PictureBox();
            pcbNhap = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXacNhanBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonBan_CT).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DimGray;
            groupBox1.Controls.Add(txtGhiChuHoaDon);
            groupBox1.Controls.Add(cboLoaiHoaDon);
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(170, 66);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1041, 179);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hóa đơn";
            // 
            // txtGhiChuHoaDon
            // 
            txtGhiChuHoaDon.Location = new Point(156, 121);
            txtGhiChuHoaDon.Name = "txtGhiChuHoaDon";
            txtGhiChuHoaDon.Size = new Size(722, 27);
            txtGhiChuHoaDon.TabIndex = 2;
            // 
            // cboLoaiHoaDon
            // 
            cboLoaiHoaDon.FormattingEnabled = true;
            cboLoaiHoaDon.Location = new Point(569, 36);
            cboLoaiHoaDon.Name = "cboLoaiHoaDon";
            cboLoaiHoaDon.Size = new Size(275, 27);
            cboLoaiHoaDon.TabIndex = 1;
            cboLoaiHoaDon.SelectedIndexChanged += cboLoaiHoaDon_SelectedIndexChanged;
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(156, 79);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(275, 27);
            cboKhachHang.TabIndex = 1;
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(156, 33);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(275, 27);
            cboNhanVien.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Location = new Point(453, 44);
            label7.Name = "label7";
            label7.Size = new Size(103, 19);
            label7.TabIndex = 0;
            label7.Text = "Loại hóa đơn:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(16, 124);
            label2.Name = "label2";
            label2.Size = new Size(125, 19);
            label2.TabIndex = 0;
            label2.Text = "Ghi chú hóa đơn:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(49, 82);
            label3.Name = "label3";
            label3.Size = new Size(92, 19);
            label3.TabIndex = 0;
            label3.Text = "Khách hàng:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(36, 36);
            label1.Name = "label1";
            label1.Size = new Size(105, 19);
            label1.TabIndex = 0;
            label1.Text = "Nhân viên lập:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.DimGray;
            groupBox2.Controls.Add(pcbXoa);
            groupBox2.Controls.Add(pcbXacNhanBan);
            groupBox2.Controls.Add(dgvHoaDonBan_CT);
            groupBox2.Controls.Add(numSoLuongBan);
            groupBox2.Controls.Add(numDonGiaBan);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.Location = new Point(170, 267);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1041, 425);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết hóa đơn";
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.DimGray;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(851, 14);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(89, 73);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 14;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbXacNhanBan
            // 
            pcbXacNhanBan.Image = Properties.Resources.xacnhan;
            pcbXacNhanBan.Location = new Point(677, 13);
            pcbXacNhanBan.Name = "pcbXacNhanBan";
            pcbXacNhanBan.Size = new Size(122, 74);
            pcbXacNhanBan.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXacNhanBan.TabIndex = 15;
            pcbXacNhanBan.TabStop = false;
            pcbXacNhanBan.Click += pcbXacNhanBan_Click;
            // 
            // dgvHoaDonBan_CT
            // 
            dgvHoaDonBan_CT.AllowUserToAddRows = false;
            dgvHoaDonBan_CT.AllowUserToDeleteRows = false;
            dgvHoaDonBan_CT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonBan_CT.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonBan_CT.Columns.AddRange(new DataGridViewColumn[] { colId, TenSanPham, DonGiaBan, SoLuongBan, ThanhTien });
            dgvHoaDonBan_CT.Location = new Point(10, 93);
            dgvHoaDonBan_CT.MultiSelect = false;
            dgvHoaDonBan_CT.Name = "dgvHoaDonBan_CT";
            dgvHoaDonBan_CT.RowHeadersWidth = 51;
            dgvHoaDonBan_CT.Size = new Size(986, 303);
            dgvHoaDonBan_CT.TabIndex = 6;
            // 
            // colId
            // 
            colId.DataPropertyName = "SanPhamID";
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            DonGiaBan.HeaderText = "Đơn giá bán";
            DonGiaBan.MinimumWidth = 6;
            DonGiaBan.Name = "DonGiaBan";
            // 
            // SoLuongBan
            // 
            SoLuongBan.DataPropertyName = "SoLuongBan";
            SoLuongBan.HeaderText = "Số lượng bán";
            SoLuongBan.MinimumWidth = 6;
            SoLuongBan.Name = "SoLuongBan";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // numSoLuongBan
            // 
            numSoLuongBan.Location = new Point(453, 60);
            numSoLuongBan.Name = "numSoLuongBan";
            numSoLuongBan.Size = new Size(150, 27);
            numSoLuongBan.TabIndex = 4;
            // 
            // numDonGiaBan
            // 
            numDonGiaBan.Location = new Point(242, 60);
            numDonGiaBan.Name = "numDonGiaBan";
            numDonGiaBan.Size = new Size(150, 27);
            numDonGiaBan.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Location = new Point(453, 37);
            label6.Name = "label6";
            label6.Size = new Size(102, 19);
            label6.TabIndex = 3;
            label6.Text = "Số lượng bán:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Location = new Point(242, 37);
            label5.Name = "label5";
            label5.Size = new Size(94, 19);
            label5.TabIndex = 3;
            label5.Text = "Đơn giá bán:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(20, 37);
            label4.Name = "label4";
            label4.Size = new Size(78, 19);
            label4.TabIndex = 3;
            label4.Text = "Sản phẩm:";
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
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.MediumTurquoise;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(12, 93);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(114, 79);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 27;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbInHoaDon
            // 
            pcbInHoaDon.Image = Properties.Resources.invoiec;
            pcbInHoaDon.Location = new Point(9, 216);
            pcbInHoaDon.Name = "pcbInHoaDon";
            pcbInHoaDon.Size = new Size(114, 85);
            pcbInHoaDon.SizeMode = PictureBoxSizeMode.Zoom;
            pcbInHoaDon.TabIndex = 26;
            pcbInHoaDon.TabStop = false;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.MediumTurquoise;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(9, 339);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(117, 71);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 28;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.MediumTurquoise;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(12, 582);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(114, 79);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 30;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.MediumTurquoise;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(9, 456);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(114, 79);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 29;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // HoaDonBan_CTForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1328, 757);
            Controls.Add(pcbLuu);
            Controls.Add(pcbXuat);
            Controls.Add(pcbNhap);
            Controls.Add(pcbThoat);
            Controls.Add(pcbInHoaDon);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "HoaDonBan_CTForm";
            Text = "Hóa Đơn Bán Chi Tiết";
            Load += HoaDonBan_CTForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXacNhanBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonBan_CT).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtGhiChuHoaDon;
        private ComboBox cboKhachHang;
        private ComboBox cboNhanVien;
        private Label label2;
        private Label label3;
        private Label label1;
        private GroupBox groupBox2;
        private NumericUpDown numSoLuongBan;
        private NumericUpDown numDonGiaBan;
        private Label label6;
        private Label label5;
        private Label label4;
        private ComboBox cboSanPham;
        private DataGridView dgvHoaDonBan_CT;
        private PictureBox pcbLuu;
        private PictureBox pcbInHoaDon;
        private PictureBox pcbThoat;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbXacNhanBan;
        private PictureBox pcbXoa;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonGiaBan;
        private DataGridViewTextBoxColumn SoLuongBan;
        private DataGridViewTextBoxColumn ThanhTien;
        private ComboBox cboLoaiHoaDon;
        private Label label7;
    }
}