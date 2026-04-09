namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class PhieuThanhToanForm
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
            pcbHuyBo = new PictureBox();
            txtSoTien = new TextBox();
            dtpNgayThanhToan = new DateTimePicker();
            cbTrangThai = new ComboBox();
            cbPhuongThuc = new ComboBox();
            cbHoaDon = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvPhieuThanhToan = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            NgayThanhToan = new DataGridViewTextBoxColumn();
            SoTien = new DataGridViewTextBoxColumn();
            PhuongThuc = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            pcbXuat = new PictureBox();
            pcbNhap = new PictureBox();
            pcbTimKiem = new PictureBox();
            pcbThoat = new PictureBox();
            pcbLuu = new PictureBox();
            pcbSua = new PictureBox();
            pcbXoa = new PictureBox();
            pcbThem = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuThanhToan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DimGray;
            groupBox1.Controls.Add(pcbHuyBo);
            groupBox1.Controls.Add(txtSoTien);
            groupBox1.Controls.Add(dtpNgayThanhToan);
            groupBox1.Controls.Add(cbTrangThai);
            groupBox1.Controls.Add(cbPhuongThuc);
            groupBox1.Controls.Add(cbHoaDon);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(228, 40);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1053, 184);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin phiếu thanh toán";
            // 
            // pcbHuyBo
            // 
            pcbHuyBo.Image = Properties.Resources.huyTimKiem;
            pcbHuyBo.Location = new Point(862, 41);
            pcbHuyBo.Name = "pcbHuyBo";
            pcbHuyBo.Size = new Size(106, 98);
            pcbHuyBo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbHuyBo.TabIndex = 9;
            pcbHuyBo.TabStop = false;
            pcbHuyBo.Click += pcbHuyBo_Click;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(537, 26);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(250, 27);
            txtSoTien.TabIndex = 3;
            // 
            // dtpNgayThanhToan
            // 
            dtpNgayThanhToan.Format = DateTimePickerFormat.Short;
            dtpNgayThanhToan.Location = new Point(143, 112);
            dtpNgayThanhToan.Name = "dtpNgayThanhToan";
            dtpNgayThanhToan.Size = new Size(250, 27);
            dtpNgayThanhToan.TabIndex = 2;
            // 
            // cbTrangThai
            // 
            cbTrangThai.FormattingEnabled = true;
            cbTrangThai.Items.AddRange(new object[] { "Đã thanh toán", "Chưa thanh toán" });
            cbTrangThai.Location = new Point(537, 126);
            cbTrangThai.Name = "cbTrangThai";
            cbTrangThai.Size = new Size(250, 27);
            cbTrangThai.TabIndex = 1;
            // 
            // cbPhuongThuc
            // 
            cbPhuongThuc.FormattingEnabled = true;
            cbPhuongThuc.Items.AddRange(new object[] { "Tiền mặt" });
            cbPhuongThuc.Location = new Point(537, 73);
            cbPhuongThuc.Name = "cbPhuongThuc";
            cbPhuongThuc.Size = new Size(250, 27);
            cbPhuongThuc.TabIndex = 1;
            // 
            // cbHoaDon
            // 
            cbHoaDon.FormattingEnabled = true;
            cbHoaDon.Location = new Point(143, 54);
            cbHoaDon.Name = "cbHoaDon";
            cbHoaDon.Size = new Size(250, 27);
            cbHoaDon.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Location = new Point(433, 134);
            label5.Name = "label5";
            label5.Size = new Size(80, 19);
            label5.TabIndex = 0;
            label5.Text = "Trạng thái:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(413, 81);
            label4.Name = "label4";
            label4.Size = new Size(100, 19);
            label4.TabIndex = 0;
            label4.Text = "Phương thức:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(433, 34);
            label3.Name = "label3";
            label3.Size = new Size(62, 19);
            label3.TabIndex = 0;
            label3.Text = "Số tiền:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(2, 120);
            label2.Name = "label2";
            label2.Size = new Size(122, 19);
            label2.TabIndex = 0;
            label2.Text = "Ngày thanh toán:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(52, 62);
            label1.Name = "label1";
            label1.Size = new Size(72, 19);
            label1.TabIndex = 0;
            label1.Text = "Hóa đơn:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.DimGray;
            groupBox2.Controls.Add(dgvPhieuThanhToan);
            groupBox2.Location = new Point(225, 243);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1053, 514);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách phiếu thanh toán";
            // 
            // dgvPhieuThanhToan
            // 
            dgvPhieuThanhToan.AllowUserToAddRows = false;
            dgvPhieuThanhToan.AllowUserToDeleteRows = false;
            dgvPhieuThanhToan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuThanhToan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieuThanhToan.Columns.AddRange(new DataGridViewColumn[] { Id, NgayThanhToan, SoTien, PhuongThuc, TrangThai });
            dgvPhieuThanhToan.Dock = DockStyle.Fill;
            dgvPhieuThanhToan.Location = new Point(3, 23);
            dgvPhieuThanhToan.MultiSelect = false;
            dgvPhieuThanhToan.Name = "dgvPhieuThanhToan";
            dgvPhieuThanhToan.RowHeadersWidth = 51;
            dgvPhieuThanhToan.Size = new Size(1047, 488);
            dgvPhieuThanhToan.TabIndex = 0;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            // 
            // NgayThanhToan
            // 
            NgayThanhToan.DataPropertyName = "NgayThanhToan";
            NgayThanhToan.HeaderText = "Ngày thanh toán";
            NgayThanhToan.MinimumWidth = 6;
            NgayThanhToan.Name = "NgayThanhToan";
            // 
            // SoTien
            // 
            SoTien.DataPropertyName = "SoTien";
            SoTien.HeaderText = "Số tiền";
            SoTien.MinimumWidth = 6;
            SoTien.Name = "SoTien";
            // 
            // PhuongThuc
            // 
            PhuongThuc.DataPropertyName = "PhuongThuc";
            PhuongThuc.HeaderText = "Phương thức";
            PhuongThuc.MinimumWidth = 6;
            PhuongThuc.Name = "PhuongThuc";
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.MediumTurquoise;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(12, 712);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(150, 93);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 24;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.MediumTurquoise;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(12, 601);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(150, 93);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 17;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.MediumTurquoise;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(28, 504);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(150, 80);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 23;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.MediumTurquoise;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(28, 400);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(150, 86);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 22;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.MediumTurquoise;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(28, 297);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(134, 78);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 21;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.MediumTurquoise;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(28, 202);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(150, 79);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 20;
            pcbSua.TabStop = false;
            pcbSua.Click += pcbSua_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.MediumTurquoise;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(28, 113);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(150, 72);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 19;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbThem
            // 
            pcbThem.BackColor = Color.MediumTurquoise;
            pcbThem.BackgroundImageLayout = ImageLayout.None;
            pcbThem.Image = Properties.Resources.add;
            pcbThem.Location = new Point(28, 12);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(150, 80);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 18;
            pcbThem.TabStop = false;
            pcbThem.Click += pcbThem_Click;
            // 
            // PhieuThanhToanForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1394, 817);
            Controls.Add(pcbXuat);
            Controls.Add(pcbNhap);
            Controls.Add(pcbTimKiem);
            Controls.Add(pcbThoat);
            Controls.Add(pcbLuu);
            Controls.Add(pcbSua);
            Controls.Add(pcbXoa);
            Controls.Add(pcbThem);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "PhieuThanhToanForm";
            Text = "Phiếu thanh toán";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhieuThanhToan).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtSoTien;
        private DateTimePicker dtpNgayThanhToan;
        private ComboBox cbTrangThai;
        private ComboBox cbPhuongThuc;
        private ComboBox cbHoaDon;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private DataGridView dgvPhieuThanhToan;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbTimKiem;
        private PictureBox pcbThoat;
        private PictureBox pcbLuu;
        private PictureBox pcbSua;
        private PictureBox pcbXoa;
        private PictureBox pcbThem;
        private PictureBox pcbHuyBo;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn NgayThanhToan;
        private DataGridViewTextBoxColumn SoTien;
        private DataGridViewTextBoxColumn PhuongThuc;
        private DataGridViewTextBoxColumn TrangThai;
    }
}