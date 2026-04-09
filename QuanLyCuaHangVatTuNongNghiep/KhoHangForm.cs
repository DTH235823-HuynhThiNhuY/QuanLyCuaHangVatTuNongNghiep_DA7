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
    public partial class KhoHangForm : Form
    {
        public KhoHangForm()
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
        bool dangTimKiem = false;
        int id;
        bool dangChinhSua = false;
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
        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            // Hover vào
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
            PictureBox pcb = sender as PictureBox;
            pcb.BackColor = Color.FromArgb(0, 120, 215);
            pcb.Padding = new Padding(3);
        }

        private void Pcb_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pcb = sender as PictureBox;
            pcb.BackColor = Color.Transparent;
            pcb.Padding = new Padding(0);
        }

        private void Pcb_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox pcb = sender as PictureBox;
            pcb.BackColor = Color.FromArgb(0, 150, 136);
        }

        private void Pcb_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox pcb = sender as PictureBox;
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
        BindingSource bs = new BindingSource();

        void LoadData()
        {
            var data = context.KhoHangs
                .Select(k => new
                {
                    k.colId,
                    TenSanPham = k.SanPham.TenSanPham,
                    k.SoLuongTon,
                    k.NgayCapNhat
                }).ToList();

            bs.DataSource = data;
            dgvKhoHang.DataSource = bs;
        }
        private void KhoHang_Load(object sender, EventArgs e)
        {
            

            BatTatChucNang(false);
            dgvKhoHang.AutoGenerateColumns = false;
            cboSanPham.DataSource = context.SanPhams.ToList();
            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "colId";

            LoadData();
        }
        void BatTatChucNang(bool gt)
        {
            dangChinhSua = gt;

            cboSanPham.Enabled = gt;
            numSoLuong.Enabled = gt;
            dtpNgayCapNhat.Enabled = gt;

            pcbLuu.BackColor = gt ? Color.Transparent : Color.Gray;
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

            // Reset input
            cboSanPham.SelectedIndex = -1;
            numSoLuong.Value = 0;
            dtpNgayCapNhat.Value = DateTime.Now;
        }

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

            if (dgvKhoHang.CurrentRow == null)
            {
                MessageBox.Show("Chọn dữ liệu!");
                return;
            }

            if (MessageBox.Show("Xóa dữ liệu?", "Xóa",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvKhoHang.CurrentRow.Cells["colId"].Value);

                var k = context.KhoHangs.Find(id);
                if (k != null)
                {
                    context.KhoHangs.Remove(k);
                    context.SaveChanges();
                }

                LoadData();
                BatTatChucNang(true);
            }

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

            if (dgvKhoHang.CurrentRow == null)
            {
                MessageBox.Show("Chọn dữ liệu!");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvKhoHang.CurrentRow.Cells["colId"].Value);
        }



        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            //  Lấy SanPhamID từ ComboBox
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            int sanPhamID = Convert.ToInt32(cboSanPham.SelectedValue);

            if (xuLyThem)
            {
                var existing = context.KhoHangs
                     .FirstOrDefault(x => x.SanPhamID == sanPhamID);

                if (existing != null)
                {
                    existing.SoLuongTon += (int)numSoLuong.Value;
                }
                else
                {
                    context.KhoHangs.Add(new KhoHang
                    {
                        SanPhamID = sanPhamID,
                        SoLuongTon = (int)numSoLuong.Value,
                        NgayCapNhat = DateTime.Now
                    });
                }
            }
            else
            {
                var k = context.KhoHangs.Find(id);
                if (k != null)
                {
                    k.SanPhamID = sanPhamID;
                    k.SoLuongTon = (int)numSoLuong.Value;
                    k.NgayCapNhat = DateTime.Now;

                    context.KhoHangs.Update(k);
                }
            }

            context.SaveChanges();
            LoadData();
            BatTatChucNang(false);

            MessageBox.Show("Lưu thành công!");
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            BatTatChucNang(true);
            pcbLuu.Enabled = false;

            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            int sanPhamID = Convert.ToInt32(cboSanPham.SelectedValue);

            var ketQua = context.KhoHangs
                .Where(k => k.SanPhamID == sanPhamID)
                .Select(k => new
                {
                    k.colId,
                    k.SanPhamID,
                    TenSanPham = k.SanPham.TenSanPham,
                    k.SoLuongTon,
                    k.NgayCapNhat
                })
                .ToList();

            bs.DataSource = ketQua;
            dgvKhoHang.DataSource = bs;

            //  bind lại
            cboSanPham.DataBindings.Clear();
            numSoLuong.DataBindings.Clear();
            dtpNgayCapNhat.DataBindings.Clear();

            cboSanPham.DataBindings.Add("SelectedValue", bs, "SanPhamID", false, DataSourceUpdateMode.Never);
            numSoLuong.DataBindings.Add("Value", bs, "SoLuongTon", false, DataSourceUpdateMode.Never);
            dtpNgayCapNhat.DataBindings.Add("Value", bs, "NgayCapNhat", false, DataSourceUpdateMode.Never);

            if (ketQua.Count == 0)
                MessageBox.Show("Không tìm thấy!");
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
            openFileDiaLog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDiaLog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDiaLog.Multiselect = false;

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
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);

                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }

                                firstRow = false;
                            }
                            else
                            {
                                table.Rows.Add();
                                int cellIndex = 0;

                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }

                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                KhoHang kh = new KhoHang();

                                //  Parse dữ liệu
                                int.TryParse(r["SanPhamID"]?.ToString(), out int spID);
                                int.TryParse(r["SoLuongTon"]?.ToString(), out int soLuong);

                                DateTime ngayCapNhat;
                                if (!DateTime.TryParse(r["NgayCapNhat"]?.ToString(), out ngayCapNhat))
                                {
                                    ngayCapNhat = DateTime.Now; // fallback
                                }

                                kh.SanPhamID = spID;
                                kh.SoLuongTon = soLuong;
                                kh.NgayCapNhat = ngayCapNhat;

                                context.KhoHangs.Add(kh);
                            }

                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng",
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            KhoHang_Load(sender, e);
                        }

                        if (firstRow)
                        {
                            MessageBox.Show("Tập tin Excel rỗng.",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            SaveFileDialog saveFileDiaLog = new SaveFileDialog();
            saveFileDiaLog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDiaLog.Filter = "Tập tin Excel|*.xlsx";

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[4]{
                new DataColumn("Id", typeof(int)),
                new DataColumn("TenSanPham", typeof(string)),
                new DataColumn("SoLuongTon", typeof(int)),
                new DataColumn("NgayCapNhat", typeof(DateTime))
            });

                    var khoHang = context.KhoHangs
                        .Select(k => new
                        {
                            k.colId,
                            TenSanPham = k.SanPham.TenSanPham,
                            k.SoLuongTon,
                            k.NgayCapNhat
                        })
                        .ToList();

                    if (khoHang != null)
                    {
                        foreach (var k in khoHang)
                        {
                            table.Rows.Add(k.colId, k.TenSanPham, k.SoLuongTon, k.NgayCapNhat);
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhoHang");
                        sheet.Columns().AdjustToContents();

                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu kho hàng thành công",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);

            LoadData();
            BatTatChucNang(false);
        }

        private void dgvKhoHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvKhoHang.CurrentRow == null) return;

            id = Convert.ToInt32(dgvKhoHang.CurrentRow.Cells["colId"].Value);

            var k = context.KhoHangs.Find(id);
            if (k != null)
            {
                cboSanPham.SelectedValue = k.SanPhamID;
                numSoLuong.Value = k.SoLuongTon;
                dtpNgayCapNhat.Value = k.NgayCapNhat;
            }
        }
    }
}
