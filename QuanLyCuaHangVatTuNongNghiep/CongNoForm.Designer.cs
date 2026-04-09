namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class CongNoForm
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
            dtpNgayPhatSinh = new DateTimePicker();
            txtGhiChu = new TextBox();
            txtConNo = new TextBox();
            txtDaThanhToan = new TextBox();
            txtTongTien = new TextBox();
            cbHoaDon = new ComboBox();
            label3 = new Label();
            label5 = new Label();
            label4 = new Label();
            label6 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvCongNo = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            HoaDonID = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            DaThanhToan = new DataGridViewTextBoxColumn();
            ConNo = new DataGridViewTextBoxColumn();
            NgayPhatSinh = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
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
            ((System.ComponentModel.ISupportInitialize)dgvCongNo).BeginInit();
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
            groupBox1.Controls.Add(dtpNgayPhatSinh);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(txtConNo);
            groupBox1.Controls.Add(txtDaThanhToan);
            groupBox1.Controls.Add(txtTongTien);
            groupBox1.Controls.Add(cbHoaDon);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(187, 33);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1003, 196);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin công nợ";
            // 
            // pcbHuyBo
            // 
            pcbHuyBo.Image = Properties.Resources.huyTimKiem;
            pcbHuyBo.Location = new Point(816, 47);
            pcbHuyBo.Name = "pcbHuyBo";
            pcbHuyBo.Size = new Size(106, 98);
            pcbHuyBo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbHuyBo.TabIndex = 10;
            pcbHuyBo.TabStop = false;
            // 
            // dtpNgayPhatSinh
            // 
            dtpNgayPhatSinh.Format = DateTimePickerFormat.Short;
            dtpNgayPhatSinh.Location = new Point(524, 73);
            dtpNgayPhatSinh.Name = "dtpNgayPhatSinh";
            dtpNgayPhatSinh.Size = new Size(227, 27);
            dtpNgayPhatSinh.TabIndex = 3;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(524, 119);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(227, 27);
            txtGhiChu.TabIndex = 2;
            // 
            // txtConNo
            // 
            txtConNo.Location = new Point(524, 34);
            txtConNo.Name = "txtConNo";
            txtConNo.Size = new Size(227, 27);
            txtConNo.TabIndex = 2;
            // 
            // txtDaThanhToan
            // 
            txtDaThanhToan.Location = new Point(125, 124);
            txtDaThanhToan.Name = "txtDaThanhToan";
            txtDaThanhToan.Size = new Size(240, 27);
            txtDaThanhToan.TabIndex = 2;
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(125, 76);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.Size = new Size(240, 27);
            txtTongTien.TabIndex = 2;
            // 
            // cbHoaDon
            // 
            cbHoaDon.FormattingEnabled = true;
            cbHoaDon.Location = new Point(125, 29);
            cbHoaDon.Name = "cbHoaDon";
            cbHoaDon.Size = new Size(240, 27);
            cbHoaDon.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(393, 79);
            label3.Name = "label3";
            label3.Size = new Size(113, 19);
            label3.TabIndex = 0;
            label3.Text = "Ngày phát sinh:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Location = new Point(439, 127);
            label5.Name = "label5";
            label5.Size = new Size(67, 19);
            label5.TabIndex = 0;
            label5.Text = "Ghi chú:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(443, 37);
            label4.Name = "label4";
            label4.Size = new Size(63, 19);
            label4.TabIndex = 0;
            label4.Text = "Còn nợ:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Location = new Point(6, 132);
            label6.Name = "label6";
            label6.Size = new Size(106, 19);
            label6.TabIndex = 0;
            label6.Text = "Đã thanh toán:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(34, 84);
            label2.Name = "label2";
            label2.Size = new Size(78, 19);
            label2.TabIndex = 0;
            label2.Text = "Tổng tiền:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(40, 37);
            label1.Name = "label1";
            label1.Size = new Size(72, 19);
            label1.TabIndex = 0;
            label1.Text = "Hóa đơn:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.DimGray;
            groupBox2.Controls.Add(dgvCongNo);
            groupBox2.Location = new Point(187, 261);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1006, 514);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách công nợ";
            // 
            // dgvCongNo
            // 
            dgvCongNo.AllowUserToAddRows = false;
            dgvCongNo.AllowUserToDeleteRows = false;
            dgvCongNo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCongNo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCongNo.Columns.AddRange(new DataGridViewColumn[] { Id, HoaDonID, TongTien, DaThanhToan, ConNo, NgayPhatSinh, GhiChu });
            dgvCongNo.Dock = DockStyle.Fill;
            dgvCongNo.Location = new Point(3, 23);
            dgvCongNo.MultiSelect = false;
            dgvCongNo.Name = "dgvCongNo";
            dgvCongNo.RowHeadersWidth = 51;
            dgvCongNo.Size = new Size(1000, 488);
            dgvCongNo.TabIndex = 0;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Mã công nợ";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            // 
            // HoaDonID
            // 
            HoaDonID.DataPropertyName = "HoaDonID";
            HoaDonID.HeaderText = "Mã hóa đơn";
            HoaDonID.MinimumWidth = 6;
            HoaDonID.Name = "HoaDonID";
            // 
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            TongTien.HeaderText = "Tổng tiền";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            // 
            // DaThanhToan
            // 
            DaThanhToan.DataPropertyName = "DaThanhToan";
            DaThanhToan.HeaderText = "Đã thanh toán";
            DaThanhToan.MinimumWidth = 6;
            DaThanhToan.Name = "DaThanhToan";
            // 
            // ConNo
            // 
            ConNo.DataPropertyName = "ConNo";
            ConNo.HeaderText = "Còn nợ";
            ConNo.MinimumWidth = 6;
            ConNo.Name = "ConNo";
            // 
            // NgayPhatSinh
            // 
            NgayPhatSinh.DataPropertyName = "NgayPhatSinh";
            NgayPhatSinh.HeaderText = "Ngày phát sinh";
            NgayPhatSinh.MinimumWidth = 6;
            NgayPhatSinh.Name = "NgayPhatSinh";
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.MediumTurquoise;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(24, 710);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(102, 89);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 24;
            pcbXuat.TabStop = false;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.MediumTurquoise;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(24, 605);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(102, 90);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 17;
            pcbNhap.TabStop = false;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.MediumTurquoise;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(43, 495);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(102, 91);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 23;
            pcbTimKiem.TabStop = false;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.MediumTurquoise;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(43, 382);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(102, 96);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 22;
            pcbThoat.TabStop = false;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.MediumTurquoise;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(34, 282);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(102, 79);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 21;
            pcbLuu.TabStop = false;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.MediumTurquoise;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(34, 188);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(102, 77);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 20;
            pcbSua.TabStop = false;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.MediumTurquoise;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(34, 100);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(102, 72);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 19;
            pcbXoa.TabStop = false;
            // 
            // pcbThem
            // 
            pcbThem.BackColor = Color.MediumTurquoise;
            pcbThem.BackgroundImageLayout = ImageLayout.None;
            pcbThem.Image = Properties.Resources.add;
            pcbThem.Location = new Point(34, 12);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(102, 70);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 18;
            pcbThem.TabStop = false;
            // 
            // CongNoForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1279, 807);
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
            Name = "CongNoForm";
            Text = "Công nợ";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCongNo).EndInit();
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
        private DateTimePicker dtpNgayPhatSinh;
        private TextBox txtDaThanhToan;
        private TextBox txtTongTien;
        private ComboBox cbHoaDon;
        private Label label3;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label1;
        private TextBox txtGhiChu;
        private TextBox txtConNo;
        private Label label6;
        private GroupBox groupBox2;
        private DataGridView dgvCongNo;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn HoaDonID;
        private DataGridViewTextBoxColumn TongTien;
        private DataGridViewTextBoxColumn DaThanhToan;
        private DataGridViewTextBoxColumn ConNo;
        private DataGridViewTextBoxColumn NgayPhatSinh;
        private DataGridViewTextBoxColumn GhiChu;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbTimKiem;
        private PictureBox pcbThoat;
        private PictureBox pcbLuu;
        private PictureBox pcbSua;
        private PictureBox pcbXoa;
        private PictureBox pcbThem;
        private PictureBox pcbHuyBo;
    }
}