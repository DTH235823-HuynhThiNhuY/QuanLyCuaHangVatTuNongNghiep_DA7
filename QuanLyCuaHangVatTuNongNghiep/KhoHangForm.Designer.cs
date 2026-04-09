namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class KhoHangForm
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
            label1 = new Label();
            cboSanPham = new ComboBox();
            label2 = new Label();
            numSoLuong = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            pcbHuyBo = new PictureBox();
            txtTimKiem = new TextBox();
            dtpNgayCapNhat = new DateTimePicker();
            groupBox2 = new GroupBox();
            dgvKhoHang = new DataGridView();
            pcbXuat = new PictureBox();
            pcbNhap = new PictureBox();
            pcbTimKiem = new PictureBox();
            pcbThoat = new PictureBox();
            pcbLuu = new PictureBox();
            pcbSua = new PictureBox();
            pcbXoa = new PictureBox();
            pcbThem = new PictureBox();
            colId = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            SoLuongTon = new DataGridViewTextBoxColumn();
            NgayCapNhat = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhoHang).BeginInit();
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
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(43, 51);
            label1.Name = "label1";
            label1.Size = new Size(78, 19);
            label1.TabIndex = 0;
            label1.Text = "Sản phẩm:";
            label1.UseWaitCursor = true;
            // 
            // cboSanPham
            // 
            cboSanPham.BackColor = Color.White;
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(133, 48);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(328, 27);
            cboSanPham.TabIndex = 1;
            cboSanPham.UseWaitCursor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(20, 92);
            label2.Name = "label2";
            label2.Size = new Size(101, 19);
            label2.TabIndex = 0;
            label2.Text = "Số lượng tồn:";
            label2.UseWaitCursor = true;
            // 
            // numSoLuong
            // 
            numSoLuong.BackColor = Color.White;
            numSoLuong.Location = new Point(133, 88);
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(328, 27);
            numSoLuong.TabIndex = 2;
            numSoLuong.UseWaitCursor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(503, 97);
            label3.Name = "label3";
            label3.Size = new Size(108, 19);
            label3.TabIndex = 0;
            label3.Text = "Ngày cập nhật:";
            label3.UseWaitCursor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(506, 53);
            label4.Name = "label4";
            label4.Size = new Size(78, 19);
            label4.TabIndex = 0;
            label4.Text = "Tim kiếm:";
            label4.UseWaitCursor = true;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DimGray;
            groupBox1.Controls.Add(pcbHuyBo);
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(dtpNgayCapNhat);
            groupBox1.Controls.Add(cboSanPham);
            groupBox1.Controls.Add(numSoLuong);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(189, 107);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1114, 170);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin kho hàng";
            groupBox1.UseWaitCursor = true;
            // 
            // pcbHuyBo
            // 
            pcbHuyBo.Image = Properties.Resources.huyTimKiem;
            pcbHuyBo.Location = new Point(969, 48);
            pcbHuyBo.Name = "pcbHuyBo";
            pcbHuyBo.Size = new Size(94, 92);
            pcbHuyBo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbHuyBo.TabIndex = 10;
            pcbHuyBo.TabStop = false;
            pcbHuyBo.UseWaitCursor = true;
            pcbHuyBo.Click += pcbHuyBo_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(612, 48);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(322, 27);
            txtTimKiem.TabIndex = 4;
            txtTimKiem.UseWaitCursor = true;
            // 
            // dtpNgayCapNhat
            // 
            dtpNgayCapNhat.Format = DateTimePickerFormat.Short;
            dtpNgayCapNhat.Location = new Point(639, 92);
            dtpNgayCapNhat.Name = "dtpNgayCapNhat";
            dtpNgayCapNhat.Size = new Size(139, 27);
            dtpNgayCapNhat.TabIndex = 3;
            dtpNgayCapNhat.UseWaitCursor = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.DimGray;
            groupBox2.Controls.Add(dgvKhoHang);
            groupBox2.Location = new Point(189, 310);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1117, 502);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách tồn kho";
            groupBox2.UseWaitCursor = true;
            // 
            // dgvKhoHang
            // 
            dgvKhoHang.AllowUserToAddRows = false;
            dgvKhoHang.AllowUserToDeleteRows = false;
            dgvKhoHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoHang.Columns.AddRange(new DataGridViewColumn[] { colId, TenSanPham, SoLuongTon, NgayCapNhat });
            dgvKhoHang.Dock = DockStyle.Fill;
            dgvKhoHang.Location = new Point(3, 23);
            dgvKhoHang.MultiSelect = false;
            dgvKhoHang.Name = "dgvKhoHang";
            dgvKhoHang.RowHeadersWidth = 51;
            dgvKhoHang.Size = new Size(1111, 476);
            dgvKhoHang.TabIndex = 0;
            dgvKhoHang.UseWaitCursor = true;
            dgvKhoHang.CellClick += dgvKhoHang_CellClick;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.MediumTurquoise;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(12, 765);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(118, 94);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 16;
            pcbXuat.TabStop = false;
            pcbXuat.UseWaitCursor = true;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.MediumTurquoise;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(12, 653);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(118, 94);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 9;
            pcbNhap.TabStop = false;
            pcbNhap.UseWaitCursor = true;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.MediumTurquoise;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(12, 540);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(118, 94);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 15;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.UseWaitCursor = true;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.MediumTurquoise;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(12, 426);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(118, 94);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 14;
            pcbThoat.TabStop = false;
            pcbThoat.UseWaitCursor = true;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.MediumTurquoise;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(12, 310);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(118, 94);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 13;
            pcbLuu.TabStop = false;
            pcbLuu.UseWaitCursor = true;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.MediumTurquoise;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(12, 207);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(118, 85);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 12;
            pcbSua.TabStop = false;
            pcbSua.UseWaitCursor = true;
            pcbSua.Click += pcbSua_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.MediumTurquoise;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(12, 107);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(118, 86);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 11;
            pcbXoa.TabStop = false;
            pcbXoa.UseWaitCursor = true;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbThem
            // 
            pcbThem.BackColor = Color.MediumTurquoise;
            pcbThem.BackgroundImageLayout = ImageLayout.None;
            pcbThem.Image = Properties.Resources.add;
            pcbThem.Location = new Point(12, 2);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(118, 86);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 10;
            pcbThem.TabStop = false;
            pcbThem.UseWaitCursor = true;
            pcbThem.Click += pcbThem_Click;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            // 
            // TenSanPham
            // 
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            // 
            // SoLuongTon
            // 
            SoLuongTon.HeaderText = "Số lượng tồn";
            SoLuongTon.MinimumWidth = 6;
            SoLuongTon.Name = "SoLuongTon";
            // 
            // NgayCapNhat
            // 
            NgayCapNhat.HeaderText = "Ngày cập nhật";
            NgayCapNhat.MinimumWidth = 6;
            NgayCapNhat.Name = "NgayCapNhat";
            // 
            // KhoHangForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1557, 865);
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
            Name = "KhoHangForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kho Hàng";
            UseWaitCursor = true;
            Load += KhoHang_Load;
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhoHang).EndInit();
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

        private Label label1;
        private ComboBox cboSanPham;
        private Label label2;
        private NumericUpDown numSoLuong;
        private Label label3;
        private Label label4;
        private GroupBox groupBox1;
        private TextBox txtTimKiem;
        private DateTimePicker dtpNgayCapNhat;
        private GroupBox groupBox2;
        private DataGridView dgvKhoHang;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbTimKiem;
        private PictureBox pcbThoat;
        private PictureBox pcbLuu;
        private PictureBox pcbSua;
        private PictureBox pcbXoa;
        private PictureBox pcbThem;
        private PictureBox pcbHuyBo;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn SoLuongTon;
        private DataGridViewTextBoxColumn NgayCapNhat;
    }
}