namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class HoaDonMuaForm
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
            dgvHoaDonMua = new DataGridView();
            pcbXuat = new PictureBox();
            pcbNhap = new PictureBox();
            pcbTimKiem = new PictureBox();
            pcbThoat = new PictureBox();
            pcbSua = new PictureBox();
            pcbXoa = new PictureBox();
            pcbThem = new PictureBox();
            pcbLapHoaDon = new PictureBox();
            pcbInHoaDon = new PictureBox();
            ID = new DataGridViewTextBoxColumn();
            NgayLap = new DataGridViewTextBoxColumn();
            NhanVien = new DataGridViewTextBoxColumn();
            NhaCungCap = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            XemChiTiet = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonMua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLapHoaDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DimGray;
            groupBox1.Controls.Add(dgvHoaDonMua);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1119, 445);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách hóa đơn";
            // 
            // dgvHoaDonMua
            // 
            dgvHoaDonMua.AllowUserToAddRows = false;
            dgvHoaDonMua.AllowUserToDeleteRows = false;
            dgvHoaDonMua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonMua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonMua.Columns.AddRange(new DataGridViewColumn[] { ID, NgayLap, NhanVien, NhaCungCap, GhiChu, TongTien, XemChiTiet });
            dgvHoaDonMua.Dock = DockStyle.Fill;
            dgvHoaDonMua.Location = new Point(3, 23);
            dgvHoaDonMua.MultiSelect = false;
            dgvHoaDonMua.Name = "dgvHoaDonMua";
            dgvHoaDonMua.RowHeadersWidth = 51;
            dgvHoaDonMua.Size = new Size(1113, 419);
            dgvHoaDonMua.TabIndex = 0;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.MediumTurquoise;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(956, 483);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(105, 92);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 18;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.MediumTurquoise;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(751, 483);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(105, 92);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 11;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.MediumTurquoise;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(548, 483);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(105, 92);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 17;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.MediumTurquoise;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(355, 482);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(105, 92);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 16;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.MediumTurquoise;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(174, 491);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(105, 83);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 14;
            pcbSua.TabStop = false;
            pcbSua.Click += pcbSua_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.MediumTurquoise;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(7, 491);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(105, 84);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 13;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbThem
            // 
            pcbThem.BackColor = Color.MediumTurquoise;
            pcbThem.BackgroundImageLayout = ImageLayout.None;
            pcbThem.Image = Properties.Resources.add;
            pcbThem.Location = new Point(617, -100);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(118, 86);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 12;
            pcbThem.TabStop = false;
            // 
            // pcbLapHoaDon
            // 
            pcbLapHoaDon.Image = Properties.Resources.invoice;
            pcbLapHoaDon.Location = new Point(1158, 86);
            pcbLapHoaDon.Name = "pcbLapHoaDon";
            pcbLapHoaDon.Size = new Size(167, 85);
            pcbLapHoaDon.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLapHoaDon.TabIndex = 19;
            pcbLapHoaDon.TabStop = false;
            pcbLapHoaDon.Click += pcbLapHoaDon_Click;
            // 
            // pcbInHoaDon
            // 
            pcbInHoaDon.Image = Properties.Resources.invoiec;
            pcbInHoaDon.Location = new Point(1158, 234);
            pcbInHoaDon.Name = "pcbInHoaDon";
            pcbInHoaDon.Size = new Size(167, 93);
            pcbInHoaDon.SizeMode = PictureBoxSizeMode.Zoom;
            pcbInHoaDon.TabIndex = 20;
            pcbInHoaDon.TabStop = false;
            pcbInHoaDon.Click += pcbInHoaDon_Click;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // NgayLap
            // 
            NgayLap.DataPropertyName = "NgayLap";
            NgayLap.HeaderText = "Ngày lập";
            NgayLap.MinimumWidth = 6;
            NgayLap.Name = "NgayLap";
            // 
            // NhanVien
            // 
            NhanVien.DataPropertyName = "NhanVien";
            NhanVien.HeaderText = "Nhân viên lập";
            NhanVien.MinimumWidth = 6;
            NhanVien.Name = "NhanVien";
            // 
            // NhaCungCap
            // 
            NhaCungCap.DataPropertyName = "NhaCungCap";
            NhaCungCap.HeaderText = "Nhà cung cấp";
            NhaCungCap.MinimumWidth = 6;
            NhaCungCap.Name = "NhaCungCap";
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            // 
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            TongTien.HeaderText = "Tổng tiền ";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            // 
            // XemChiTiet
            // 
            XemChiTiet.DataPropertyName = "XemChiTiet";
            XemChiTiet.HeaderText = "Chi tiết";
            XemChiTiet.MinimumWidth = 6;
            XemChiTiet.Name = "XemChiTiet";
            // 
            // HoaDonMuaForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1353, 704);
            Controls.Add(pcbInHoaDon);
            Controls.Add(pcbLapHoaDon);
            Controls.Add(pcbXuat);
            Controls.Add(pcbNhap);
            Controls.Add(pcbTimKiem);
            Controls.Add(pcbThoat);
            Controls.Add(pcbSua);
            Controls.Add(pcbXoa);
            Controls.Add(pcbThem);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "HoaDonMuaForm";
            Text = "Hoá Đơn Mua";
            Load += HoaDonMuaForm_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonMua).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLapHoaDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private DataGridView dgvHoaDonMua;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbTimKiem;
        private PictureBox pcbThoat;
        private PictureBox pcbSua;
        private PictureBox pcbXoa;
        private PictureBox pcbThem;
        private PictureBox pcbLapHoaDon;
        private PictureBox pcbInHoaDon;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn NgayLap;
        private DataGridViewTextBoxColumn NhanVien;
        private DataGridViewTextBoxColumn NhaCungCap;
        private DataGridViewTextBoxColumn GhiChu;
        private DataGridViewTextBoxColumn TongTien;
        private DataGridViewTextBoxColumn XemChiTiet;
    }
}