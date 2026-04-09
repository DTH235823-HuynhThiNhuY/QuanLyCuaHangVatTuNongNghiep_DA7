using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class SanPhamForm : Form
    {
        public SanPhamForm()
        {
            InitializeComponent();
            StyleIcon(pcbThem);
            StyleIcon(pcbSua);
            StyleIcon(pcbXoa);
            StyleIcon(pcbLuu);
            StyleIcon(pcbTimKiem);
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbThoat);
            StyleIcon(pcbHuyBo);
        }
        QuanLyVatTuContext context = new QuanLyVatTuContext();
        bool xuLyThem = false;
        int id = 0;
        bool dangChinhSua = false;
        string currentImageName = "";
        string imagesFolder = Path.Combine(Application.StartupPath, "Images");
        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (dangChinhSua)
            {
                MessageBox.Show("Đang nhập dữ liệu, không thể xóa!");
                return;
            }

            ActiveIcon(pcbXoa);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            if (dgvSanPham.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["colID"].Value);

            var sp = context.SanPhams.Find(id);
            if (sp == null) return;

            context.SanPhams.Remove(sp);
            context.SaveChanges();

            LoadData();
            MessageBox.Show("Xóa thành công!");

        }

        private void BatTatChucNang(bool giaTri)
        {
            dangChinhSua = giaTri;
            // Input
            txtTenSanPham.Enabled = giaTri;
            txtDonViTinh.Enabled = giaTri;
            cboNhaCungCap.Enabled = giaTri;
            cboLoaiSanPham.Enabled = giaTri;
            numSoLuongTon.Enabled = giaTri;
            numGiaNhap.Enabled = giaTri;
            numGiaBan.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;

            // Nút
            pcbLuu.Enabled = giaTri;

            // KHÔNG disable hết nút khác
            pcbThem.Enabled = true;
            pcbSua.Enabled = true;
            pcbXoa.Enabled = true;
            pcbTimKiem.Enabled = true;
            pcbNhap.Enabled = true;
            pcbXuat.Enabled = true;
            pcbLuu.BackColor = giaTri ? Color.Transparent : Color.Gray;
            btnDoiAnh.Enabled = giaTri;
        }
        void LoadComboBox()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPhams.ToList();
            cboLoaiSanPham.DisplayMember = "TenLoai";
            cboLoaiSanPham.ValueMember = "colId"; // int

            cboNhaCungCap.DataSource = context.NhaCungCaps.ToList();
            cboNhaCungCap.DisplayMember = "TenNhaCungCap";
            cboNhaCungCap.ValueMember = "ID"; // int
        }

        void LoadData()
        {
            dgvSanPham.AutoGenerateColumns = false;

            var data = context.SanPhams
                .Select(x => new DanhSachSanPham
                {
                    ID = x.colId,
                    TenSanPham = x.TenSanPham,
                    LoaiSanPham = x.LoaiSanPham.TenLoai,
                    DonViTinh = x.DonViTinh,
                    NhaCungCap = x.NhaCungCap.TenNhaCungCap,
                    SoLuongTon = x.SoLuongTon,
                    GiaNhap = x.GiaNhap,
                    GiaBan = x.GiaBan,
                    HanSuDung = x.HanSuDung,
                    HinhAnh = x.HinhAnh
                }).ToList();

            dgvSanPham.DataSource = data;
        }

        private void SanPhamForm_Load(object sender, EventArgs e)
        {
            
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);


            dgvSanPham.BorderStyle = BorderStyle.None;
            dgvSanPham.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvSanPham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvSanPham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 43, 54);
            dgvSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSanPham.EnableHeadersVisualStyles = false;
            LoadComboBox();
            LoadData();
            BatTatChucNang(false);
            


        }

        private void pcbThem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThem);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenSanPham.Clear();
            txtDonViTinh.Clear();
            numGiaNhap.Value = 0;
            numGiaBan.Value = 0;
            numSoLuongTon.Value = 0;
            currentImageName = "";
            picHinhAnh.Image = null;
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (dangChinhSua)
            {
                MessageBox.Show("Đang nhập dữ liệu, không thể sửa!");
                return;
            }
            ActiveIcon(pcbSua);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            if (dgvSanPham.CurrentRow == null) return;

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["colId"].Value);
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
            {
                MessageBox.Show("Nhập tên sản phẩm!");
                return;
            }

            SanPham sp;

            if (xuLyThem)
            {
                sp = new SanPham();
                context.SanPhams.Add(sp);
            }
            else
            {
                sp = context.SanPhams.Find(id);
                if (sp == null) return;
            }

            sp.TenSanPham = txtTenSanPham.Text;
            sp.DonViTinh = txtDonViTinh.Text;

            
            sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
            sp.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;

            sp.GiaNhap = numGiaNhap.Value;
            sp.GiaBan = numGiaBan.Value;
            sp.SoLuongTon = (int)numSoLuongTon.Value;
            sp.HanSuDung = dtpHanSuDung.Value;
            sp.HinhAnh = currentImageName;

            context.SaveChanges();
            LoadData();
            BatTatChucNang(true);

            MessageBox.Show("Lưu thành công!");
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThoat);
            this.Close();
        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);
            string keyword = txtTenSanPham.Text.Trim().ToLower();

            var result = context.SanPhams
                .Where(sp =>
                    sp.TenSanPham.ToLower().Contains(keyword) ||
                    sp.LoaiSanPham.TenLoai.ToLower().Contains(keyword) ||
                    sp.NhaCungCap.TenNhaCungCap.ToLower().Contains(keyword)
                )
                .Select(r => new DanhSachSanPham
                {
                    ID = r.colId,
                    TenSanPham = r.TenSanPham,
                    LoaiSanPham = r.LoaiSanPham.TenLoai,
                    DonViTinh = r.DonViTinh,
                    NhaCungCap = r.NhaCungCap.TenNhaCungCap,
                    SoLuongTon = r.SoLuongTon,
                    GiaNhap = r.GiaNhap,
                    GiaBan = r.GiaBan,
                    HanSuDung = r.HanSuDung,
                    HinhAnh = r.HinhAnh
                }).ToList();

            dgvSanPham.DataSource = result;

            if (result.Count == 0)
            {
                MessageBox.Show("Không tìm thấy kết quả!");
            }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);
            SaveFileDialog saveFileDiaLog = new SaveFileDialog();
            saveFileDiaLog.Title = "Xuất dữ liệu Sản phẩm ra Excel";
            saveFileDiaLog.Filter = "Tập tin Excel|*.xlsx";

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[]
                    {
            new DataColumn("ID", typeof(int)),
            new DataColumn("TenSanPham", typeof(string)),
            new DataColumn("LoaiSanPhamID", typeof(int)),
            new DataColumn("DonViTinh", typeof(string)),
            new DataColumn("GiaNhap", typeof(decimal)),
            new DataColumn("GiaBan", typeof(decimal)),
            new DataColumn("HanSuDung", typeof(DateTime)),
            new DataColumn("HinhAnh", typeof(string)),
            new DataColumn("NhaCungCapID", typeof(int)),
            new DataColumn("SoLuongTon", typeof(int))
                    });

                    var dsSanPham = context.SanPhams.ToList();

                    if (dsSanPham != null)
                    {
                        foreach (var sp in dsSanPham)
                        {
                            table.Rows.Add(
                                sp.colId,
                                sp.TenSanPham,
                                sp.LoaiSanPhamID,
                                sp.DonViTinh,
                                sp.GiaNhap,
                                sp.GiaBan,
                                sp.HanSuDung,
                                sp.HinhAnh,
                                sp.NhaCungCapID,
                                sp.SoLuongTon
                            );
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "SanPham");
                        sheet.Columns().AdjustToContents();

                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Xuất Excel thành công!",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            OpenFileDialog openFileDiaLog = new OpenFileDialog();
            openFileDiaLog.Title = "Nhập dữ liệu Sản phẩm từ Excel";
            openFileDiaLog.Filter = "Tập tin Excel|*.xls;*.xlsx";

            if (openFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    using (XLWorkbook workbook = new XLWorkbook(openFileDiaLog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";

                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            // Header
                            if (firstRow)
                            {
                                readRange = $"1:{row.LastCellUsed().Address.ColumnNumber}";
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }
                                firstRow = false;
                            }
                            else
                            {
                                table.Rows.Add();
                                int i = 0;

                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][i] = cell.Value.ToString();
                                    i++;
                                }
                            }
                        }

                        // ====== ĐỔ VÀO DB ======
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                SanPham sp = new SanPham();

                                sp.TenSanPham = r["TenSanPham"]?.ToString();
                                sp.DonViTinh = r["DonViTinh"]?.ToString();

                                int.TryParse(r["LoaiSanPhamID"]?.ToString(), out int loaiID);
                                sp.LoaiSanPhamID = loaiID;

                                int.TryParse(r["NhaCungCapID"]?.ToString(), out int ncc);
                                sp.NhaCungCapID = ncc;

                                int.TryParse(r["SoLuongTon"]?.ToString(), out int sl);
                                sp.SoLuongTon = sl;

                                decimal.TryParse(r["GiaNhap"]?.ToString(), out decimal giaNhap);
                                sp.GiaNhap = giaNhap;

                                decimal.TryParse(r["GiaBan"]?.ToString(), out decimal giaBan);
                                sp.GiaBan = giaBan;

                                var value = r["HanSuDung"]?.ToString();

                                if (!string.IsNullOrEmpty(value))
                                {
                                    if (double.TryParse(value, out double oaDate))
                                        sp.HanSuDung = DateTime.FromOADate(oaDate);
                                    else if (DateTime.TryParse(value, out DateTime hsd))
                                        sp.HanSuDung = hsd;
                                }

                                context.SanPhams.Add(sp);
                            }

                            context.SaveChanges();

                            MessageBox.Show("Nhập thành công " + table.Rows.Count + " sản phẩm!",
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Load lại
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("File Excel rỗng!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);

            txtTenSanPham.Clear();
            LoadData(); // load lại toàn bộ danh sách
        }
        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            pcb.MouseEnter -= Pcb_MouseEnter;
            pcb.MouseLeave -= Pcb_MouseLeave;
            pcb.MouseDown -= Pcb_MouseDown;
            pcb.MouseUp -= Pcb_MouseUp;

            pcb.MouseEnter += Pcb_MouseEnter;
            pcb.MouseLeave += Pcb_MouseLeave;
            pcb.MouseDown += Pcb_MouseDown;
            pcb.MouseUp += Pcb_MouseUp;
        }

        private void Pcb_MouseEnter(object sender, EventArgs e)
        {
            var pcb = sender as PictureBox;
            pcb.BackColor = Color.FromArgb(0, 120, 215);
            pcb.Padding = new Padding(3);
        }

        private void Pcb_MouseLeave(object sender, EventArgs e)
        {
            var pcb = sender as PictureBox;
            pcb.BackColor = Color.Transparent;
            pcb.Padding = new Padding(0);
        }

        private void Pcb_MouseDown(object sender, MouseEventArgs e)
        {
            var pcb = sender as PictureBox;
            pcb.BackColor = Color.FromArgb(0, 150, 136);
        }

        private void Pcb_MouseUp(object sender, MouseEventArgs e)
        {
            var pcb = sender as PictureBox;
            pcb.BackColor = Color.FromArgb(0, 120, 215);
        }
        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pcb)
                {
                    pcb.BackColor = Color.Transparent;
                }
            }

            current.BackColor = Color.FromArgb(0, 120, 215);
        }
        Image MakeGray(Image original)
        {
            Bitmap bmp = new Bitmap(original.Width, original.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                ColorMatrix colorMatrix = new ColorMatrix(new float[][]
                {
            new float[] {0.3f, 0.3f, 0.3f, 0, 0},
            new float[] {0.59f, 0.59f, 0.59f, 0, 0},
            new float[] {0.11f, 0.11f, 0.11f, 0, 0},
            new float[] {0, 0, 0, 1, 0},
            new float[] {0, 0, 0, 0, 1}
                });

                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(colorMatrix);

                g.DrawImage(original,
                    new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, original.Width, original.Height,
                    GraphicsUnit.Pixel,
                    attributes);
            }

            return bmp;
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image|*.jpg;*.png;*.jpeg";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string name = Guid.NewGuid() + Path.GetExtension(dlg.FileName);
                string path = Path.Combine(imagesFolder, name);

                File.Copy(dlg.FileName, path, true);

                currentImageName = name;
                picHinhAnh.Image = Image.FromFile(path);
            }
        }

        private void btnXoayAnh_Click(object sender, EventArgs e)
        {
            if (picHinhAnh.Image == null)
            {
                MessageBox.Show("Chưa có ảnh để xoay!");
                return;
            }

            // Xoay phải
            picHinhAnh.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);

            // Xoay trái
            picHinhAnh.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);

            // Lật ngang
            picHinhAnh.Image.RotateFlip(RotateFlipType.RotateNoneFlipX);

            // Lật dọc
            picHinhAnh.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

            // Lưu lại ảnh nếu có ID
            if (id > 0)
            {
                var sp = context.SanPhams.Find(id);
                if (sp != null && !string.IsNullOrEmpty(sp.HinhAnh))
                {
                    string path = Path.Combine(imagesFolder, sp.HinhAnh);

                    try
                    {
                        picHinhAnh.Image.Save(path); // ghi đè ảnh cũ
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi lưu ảnh: " + ex.Message);
                    }
                }
            }
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSanPham.CurrentRow == null) return;

            id = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["colId"].Value);

            var sp = context.SanPhams.Find(id);
            if (sp == null) return;

            txtTenSanPham.Text = sp.TenSanPham;
            txtDonViTinh.Text = sp.DonViTinh;

            cboLoaiSanPham.SelectedValue = sp.LoaiSanPhamID;   
            cboNhaCungCap.SelectedValue = sp.NhaCungCapID;     

            numGiaNhap.Value = sp.GiaNhap;
            numGiaBan.Value = sp.GiaBan;
            numSoLuongTon.Value = sp.SoLuongTon;
            dtpHanSuDung.Value = sp.HanSuDung;

            currentImageName = sp.HinhAnh;

            string path = Path.Combine(imagesFolder, sp.HinhAnh ?? "");
            picHinhAnh.Image = File.Exists(path) ? Image.FromFile(path) : null;
        }
    }
}
