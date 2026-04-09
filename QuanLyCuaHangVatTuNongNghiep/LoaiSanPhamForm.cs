using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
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
    public partial class LoaiSanPhamForm : Form
    {
        public LoaiSanPhamForm()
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
        QuanLyVatTuContext context = new QuanLyVatTuContext(); //Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // kiểm tra có nhấn vao nút Thêm hay không?
        int id; // Lấy mã loại sản phẩm (dùng cho sửa và xóa)
        bool dangChinhSua = false;
        void LoadData()
        {
            // Giải phóng context cũ nếu có để làm sạch bộ nhớ đệm
            if (context != null) context.Dispose();

            context = new QuanLyVatTuContext();

            dgvLoaiSanPham.AutoGenerateColumns = false;

            // Sử dụng AsNoTracking để đảm bảo lấy dữ liệu trực tiếp từ DB, không qua cache
            var list = context.LoaiSanPhams
                .Select(x => new
                {
                    colId = x.colId,
                    TenLoai = x.TenLoai
                })
                .ToList();

            dgvLoaiSanPham.DataSource = list;

            if (dgvLoaiSanPham.Rows.Count > 0)
                dgvLoaiSanPham.ClearSelection();

            id = 0;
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
            openFileDiaLog.Multiselect = true;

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
                            // Đọc dòng tiêu đề đầu tiên
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }
                                firstRow = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo)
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
                                LoaiSanPham lsp = new LoaiSanPham();
                                if (table.Columns.Contains("TenLoai"))
                                {
                                    
                                    lsp.TenLoai = r["TenLoai"]?.ToString()?.Trim();
                                }
                                context.LoaiSanPhams.Add(lsp);
                            }
                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoaiSanPhamForm_Load(sender, e);
                        }
                        if (firstRow)
                        {
                            MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                        }
                    }

                }
                catch (Exception ex)
                {
                    {
                        MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    }
                }
            }
        }

        private void BatTatChucNang(bool giaTri)
        {
            dangChinhSua = giaTri;
            txtTenLoai.Enabled = giaTri;
            pcbLuu.Enabled = giaTri;

            // KHÔNG khóa hết nút
            pcbThem.Enabled = true;
            pcbSua.Enabled = true;
            pcbXoa.Enabled = true;
            pcbTimKiem.Enabled = true;
            pcbNhap.Enabled = true;
            pcbXuat.Enabled = true;
            pcbLuu.BackColor = giaTri ? Color.Transparent : Color.Gray;
        }

        private void LoaiSanPhamForm_Load(object sender, EventArgs e)
        {
            dgvLoaiSanPham.BorderStyle = BorderStyle.None;
            dgvLoaiSanPham.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvLoaiSanPham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvLoaiSanPham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 43, 54);
            dgvLoaiSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLoaiSanPham.EnableHeadersVisualStyles = false;
            BatTatChucNang(false);
            LoadData();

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

                    table.Columns.AddRange(new DataColumn[2]{
                        new DataColumn("colId", typeof(int)),
                        new DataColumn("TenLoai", typeof(string))
                    });
                    var loaiSanPham = context.LoaiSanPhams.ToList();
                    if (loaiSanPham != null)
                    {
                        foreach (var p in loaiSanPham)
                        {
                            table.Rows.Add(p.colId, p.TenLoai);
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LoaiSanPham");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }

                }
                catch (Exception ex)
                {
                    {
                        MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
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
            txtTenLoai.Clear();
            txtTenLoai.Focus();
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (dangChinhSua)
            {
                MessageBox.Show("Đang nhập dữ liệu! Không thể xóa");
                return;
            }

            ActiveIcon(pcbXoa);

            if (dgvLoaiSanPham.CurrentRow == null)
            {
                MessageBox.Show("Chọn loại sản phẩm!");
                return;
            }

            if (MessageBox.Show("Xác nhận xóa?", "Xóa",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var row = dgvLoaiSanPham.CurrentRow;

                if (row.Cells["colId"].Value == null) return;

                int deleteId = Convert.ToInt32(row.Cells["colId"].Value);

                var lsp = context.LoaiSanPhams.Find(deleteId);
                if (lsp != null)
                {
                    context.LoaiSanPhams.Remove(lsp);
                    context.SaveChanges();
                }

                LoadData();
            }
        }


        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (dangChinhSua)
            {
                MessageBox.Show("Đang nhập dữ liệu! Không thể xóa");
                return;
            }

           

            ActiveIcon(pcbSua);

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            if (dgvLoaiSanPham.CurrentRow == null)
            {
                MessageBox.Show("Chọn loại sản phẩm!");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);

            var row = dgvLoaiSanPham.CurrentRow;

            if (row.Cells["colId"].Value != null)
                id = Convert.ToInt32(row.Cells["colId"].Value);

            txtTenLoai.Text = row.Cells["TenLoai"].Value?.ToString() ?? "";
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {

            ActiveIcon(pcbLuu);

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Nhập tên loại!");
                return;
            }

            if (xuLyThem)
            {
                context.LoaiSanPhams.Add(new LoaiSanPham
                {
                    TenLoai = txtTenLoai.Text.Trim()
                });
            }
            else
            {
                var l = context.LoaiSanPhams.Find(id);
                if (l != null)
                {
                    l.TenLoai = txtTenLoai.Text.Trim();
                }
            }

            context.SaveChanges();

            LoadData();
            txtTenLoai.Clear();
            BatTatChucNang(false);
            xuLyThem = false;

            MessageBox.Show("Lưu thành công!");
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThoat);
            this.Close();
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

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);
            txtTenLoai.Clear();
            LoadData();

        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            string keyword = txtTenLoai.Text.Trim().ToLower();

            dgvLoaiSanPham.DataSource = context.LoaiSanPhams
                .Where(x => x.TenLoai.ToLower().Contains(keyword))
                .Select(x => new
                {
                    colId = x.colId,
                    TenLoai = x.TenLoai
                })
                .ToList();
        }

        private void dgvLoaiSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvLoaiSanPham.Rows[e.RowIndex];

            if (row.Cells["colId"].Value != null)
                id = Convert.ToInt32(row.Cells["colId"].Value);

            txtTenLoai.Text = row.Cells["TenLoai"].Value?.ToString() ?? "";
        }
    }
}
