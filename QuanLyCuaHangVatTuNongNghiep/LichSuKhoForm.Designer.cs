namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class LichSuKhoForm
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
            numSoLuong = new NumericUpDown();
            dtpNgayGiaoDich = new DateTimePicker();
            groupBox1 = new GroupBox();
            pcbHuyBo = new PictureBox();
            cboLoaiGiaoDich = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            dgvLichSuKho = new DataGridView();
            pcbXuat = new PictureBox();
            pcbNhap = new PictureBox();
            pcbTimKiem = new PictureBox();
            pcbThoat = new PictureBox();
            pcbLuu = new PictureBox();
            pcbSua = new PictureBox();
            pcbXoa = new PictureBox();
            pcbThem = new PictureBox();
            colId = new DataGridViewTextBoxColumn();
            SanPham = new DataGridViewTextBoxColumn();
            NgayGiaoDich = new DataGridViewTextBoxColumn();
            LoaiGiaoDich = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuKho).BeginInit();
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
            label1.Location = new Point(13, 66);
            label1.Name = "label1";
            label1.Size = new Size(78, 19);
            label1.TabIndex = 0;
            label1.Text = "Sản phẩm:";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(101, 60);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(380, 27);
            cboSanPham.TabIndex = 1;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(101, 108);
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(380, 27);
            numSoLuong.TabIndex = 2;
            // 
            // dtpNgayGiaoDich
            // 
            dtpNgayGiaoDich.Format = DateTimePickerFormat.Short;
            dtpNgayGiaoDich.Location = new Point(684, 55);
            dtpNgayGiaoDich.Name = "dtpNgayGiaoDich";
            dtpNgayGiaoDich.Size = new Size(154, 27);
            dtpNgayGiaoDich.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DimGray;
            groupBox1.Controls.Add(pcbHuyBo);
            groupBox1.Controls.Add(cboLoaiGiaoDich);
            groupBox1.Controls.Add(cboSanPham);
            groupBox1.Controls.Add(dtpNgayGiaoDich);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(numSoLuong);
            groupBox1.Location = new Point(221, 41);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1154, 208);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin giao dịch";
            // 
            // pcbHuyBo
            // 
            pcbHuyBo.Image = Properties.Resources.huyTimKiem;
            pcbHuyBo.Location = new Point(1041, 55);
            pcbHuyBo.Name = "pcbHuyBo";
            pcbHuyBo.Size = new Size(94, 92);
            pcbHuyBo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbHuyBo.TabIndex = 10;
            pcbHuyBo.TabStop = false;
            pcbHuyBo.Click += pcbHuyBo_Click;
            // 
            // cboLoaiGiaoDich
            // 
            cboLoaiGiaoDich.FormattingEnabled = true;
            cboLoaiGiaoDich.Location = new Point(684, 110);
            cboLoaiGiaoDich.Name = "cboLoaiGiaoDich";
            cboLoaiGiaoDich.Size = new Size(322, 27);
            cboLoaiGiaoDich.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(553, 116);
            label4.Name = "label4";
            label4.Size = new Size(111, 19);
            label4.TabIndex = 0;
            label4.Text = "Loại giao dịch:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(549, 63);
            label3.Name = "label3";
            label3.Size = new Size(115, 19);
            label3.TabIndex = 0;
            label3.Text = "Ngày giao dịch:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(16, 112);
            label2.Name = "label2";
            label2.Size = new Size(75, 19);
            label2.TabIndex = 0;
            label2.Text = "Số lượng:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.DimGray;
            groupBox2.Controls.Add(dgvLichSuKho);
            groupBox2.Location = new Point(221, 266);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1157, 513);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách giao dịch";
            // 
            // dgvLichSuKho
            // 
            dgvLichSuKho.AllowUserToAddRows = false;
            dgvLichSuKho.AllowUserToDeleteRows = false;
            dgvLichSuKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSuKho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSuKho.Columns.AddRange(new DataGridViewColumn[] { colId, SanPham, NgayGiaoDich, LoaiGiaoDich, SoLuong });
            dgvLichSuKho.Dock = DockStyle.Fill;
            dgvLichSuKho.Location = new Point(3, 23);
            dgvLichSuKho.MultiSelect = false;
            dgvLichSuKho.Name = "dgvLichSuKho";
            dgvLichSuKho.RowHeadersWidth = 51;
            dgvLichSuKho.Size = new Size(1151, 487);
            dgvLichSuKho.TabIndex = 0;
            dgvLichSuKho.CellClick += dgvLichSuKho_CellClick;
            dgvLichSuKho.RowPrePaint += dgvLichSuKho_RowPrePaint;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.MediumTurquoise;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(12, 761);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(118, 94);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 16;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.MediumTurquoise;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(12, 661);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(118, 94);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 9;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.MediumTurquoise;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(12, 548);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(118, 94);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 15;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.MediumTurquoise;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(12, 434);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(118, 94);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 14;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.MediumTurquoise;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(12, 318);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(118, 94);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 13;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.MediumTurquoise;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(12, 215);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(118, 85);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 12;
            pcbSua.TabStop = false;
            pcbSua.Click += pcbSua_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.MediumTurquoise;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(12, 115);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(118, 86);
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
            pcbThem.Location = new Point(12, 12);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(118, 86);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 10;
            pcbThem.TabStop = false;
            pcbThem.Click += pcbThem_Click;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            // 
            // SanPham
            // 
            SanPham.HeaderText = "Sản phẩm";
            SanPham.MinimumWidth = 6;
            SanPham.Name = "SanPham";
            // 
            // NgayGiaoDich
            // 
            NgayGiaoDich.HeaderText = "Ngày giao dịch";
            NgayGiaoDich.MinimumWidth = 6;
            NgayGiaoDich.Name = "NgayGiaoDich";
            // 
            // LoaiGiaoDich
            // 
            LoaiGiaoDich.HeaderText = "Loại giao dịch";
            LoaiGiaoDich.MinimumWidth = 6;
            LoaiGiaoDich.Name = "LoaiGiaoDich";
            // 
            // SoLuong
            // 
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            // 
            // LichSuKhoForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1529, 861);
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
            Name = "LichSuKhoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lịch sử kho";
            Load += LichSuKhoForm_Load;
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLichSuKho).EndInit();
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
        private NumericUpDown numSoLuong;
        private DateTimePicker dtpNgayGiaoDich;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cboLoaiGiaoDich;
        private GroupBox groupBox2;
        private DataGridView dgvLichSuKho;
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
        private DataGridViewTextBoxColumn SanPham;
        private DataGridViewTextBoxColumn NgayGiaoDich;
        private DataGridViewTextBoxColumn LoaiGiaoDich;
        private DataGridViewTextBoxColumn SoLuong;
    }
}