namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class LoaiSanPhamForm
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
            txtTenLoai = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvLoaiSanPham = new DataGridView();
            pcbXuat = new PictureBox();
            pcbNhap = new PictureBox();
            pcbTimKiem = new PictureBox();
            pcbThoat = new PictureBox();
            pcbLuu = new PictureBox();
            pcbSua = new PictureBox();
            pcbXoa = new PictureBox();
            pcbThem = new PictureBox();
            colId = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiSanPham).BeginInit();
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
            groupBox1.Controls.Add(txtTenLoai);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(139, 26);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(1192, 116);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin loại sản phẩm";
            // 
            // pcbHuyBo
            // 
            pcbHuyBo.Image = Properties.Resources.huyTimKiem;
            pcbHuyBo.Location = new Point(1024, 18);
            pcbHuyBo.Name = "pcbHuyBo";
            pcbHuyBo.Size = new Size(94, 92);
            pcbHuyBo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbHuyBo.TabIndex = 9;
            pcbHuyBo.TabStop = false;
            pcbHuyBo.Click += pcbHuyBo_Click;
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(219, 43);
            txtTenLoai.Margin = new Padding(4, 3, 4, 3);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(766, 30);
            txtTenLoai.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(10, 51);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(183, 22);
            label1.TabIndex = 0;
            label1.Text = "Tên loại sản phẩm(*):";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.DimGray;
            groupBox2.Controls.Add(dgvLoaiSanPham);
            groupBox2.Location = new Point(139, 158);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(1192, 614);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách loại sản phẩm";
            // 
            // dgvLoaiSanPham
            // 
            dgvLoaiSanPham.AllowUserToAddRows = false;
            dgvLoaiSanPham.AllowUserToDeleteRows = false;
            dgvLoaiSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiSanPham.Columns.AddRange(new DataGridViewColumn[] { colId, TenLoai });
            dgvLoaiSanPham.Dock = DockStyle.Fill;
            dgvLoaiSanPham.Location = new Point(4, 26);
            dgvLoaiSanPham.Margin = new Padding(4, 3, 4, 3);
            dgvLoaiSanPham.MultiSelect = false;
            dgvLoaiSanPham.Name = "dgvLoaiSanPham";
            dgvLoaiSanPham.RowHeadersWidth = 51;
            dgvLoaiSanPham.Size = new Size(1184, 585);
            dgvLoaiSanPham.TabIndex = 0;
            dgvLoaiSanPham.CellClick += dgvLoaiSanPham_CellClick;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.MediumTurquoise;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(12, 692);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(108, 80);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 16;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.MediumTurquoise;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(12, 585);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(108, 90);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 9;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.MediumTurquoise;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(12, 485);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(108, 81);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 15;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.MediumTurquoise;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(12, 380);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(108, 87);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 14;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.MediumTurquoise;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(12, 268);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(108, 92);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 13;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.MediumTurquoise;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(12, 178);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(108, 73);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 12;
            pcbSua.TabStop = false;
            pcbSua.Click += pcbSua_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.MediumTurquoise;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(12, 87);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(108, 79);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 11;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbThem
            // 
            pcbThem.BackColor = Color.MediumTurquoise;
            pcbThem.BackgroundImageLayout = ImageLayout.None;
            pcbThem.Image = Properties.Resources.add;
            pcbThem.Location = new Point(12, 2);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(108, 79);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 10;
            pcbThem.TabStop = false;
            pcbThem.Click += pcbThem_Click;
            // 
            // colId
            // 
            colId.DataPropertyName = "colId";
            colId.HeaderText = "Id";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            // 
            // TenLoai
            // 
            TenLoai.DataPropertyName = "TenLoai";
            TenLoai.HeaderText = "Tên loại sản phẩm";
            TenLoai.MinimumWidth = 6;
            TenLoai.Name = "TenLoai";
            // 
            // LoaiSanPhamForm
            // 
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1405, 776);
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
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "LoaiSanPhamForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Loại Sản Phẩm";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoaiSanPham).EndInit();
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
        private TextBox txtTenLoai;
        private Label label1;
        private GroupBox groupBox2;
        private DataGridView dgvLoaiSanPham;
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
        private DataGridViewTextBoxColumn TenLoai;
    }
}